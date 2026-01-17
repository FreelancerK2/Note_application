import { ref, onMounted } from 'vue'

// Type definitions for Google Identity Services
declare global {
    interface Window {
        google?: {
            accounts: {
                oauth2: {
                    initTokenClient: (config: {
                        client_id: string
                        scope: string
                        callback: (response: { access_token: string; error?: string }) => void
                    }) => {
                        requestAccessToken: () => void
                    }
                }
            }
        }
    }
}

export function useGoogleAuth() {
    const isGoogleLoaded = ref(false)
    const isLoading = ref(false)
    const error = ref<string | null>(null)

    // Load Google Identity Services script
    const loadGoogleScript = (): Promise<void> => {
        return new Promise((resolve, reject) => {
            if (window.google?.accounts?.oauth2) {
                isGoogleLoaded.value = true
                resolve()
                return
            }

            const script = document.createElement('script')
            script.src = 'https://accounts.google.com/gsi/client'
            script.async = true
            script.defer = true
            script.onload = () => {
                // Wait a bit for Google to initialize
                setTimeout(() => {
                    isGoogleLoaded.value = true
                    resolve()
                }, 100)
            }
            script.onerror = () => {
                reject(new Error('Failed to load Google Identity Services'))
            }
            document.head.appendChild(script)
        })
    }

    // Initialize Google OAuth
    const initializeGoogle = async () => {
        if (isGoogleLoaded.value) return

        try {
            await loadGoogleScript()
        } catch (err: any) {
            error.value = err.message || 'Failed to initialize Google OAuth'
            throw err
        }
    }

    // Sign in with Google
    const signInWithGoogle = (): Promise<string> => {
        return new Promise((resolve, reject) => {
            if (!window.google?.accounts?.oauth2) {
                reject(new Error('Google Identity Services not loaded'))
                return
            }

            const clientId = import.meta.env.VITE_GOOGLE_CLIENT_ID
            if (!clientId) {
                const err = new Error('Google OAuth Client ID not configured. Please set VITE_GOOGLE_CLIENT_ID in your .env file')
                error.value = err.message
                reject(err)
                return
            }

            isLoading.value = true
            error.value = null

            const tokenClient = window.google.accounts.oauth2.initTokenClient({
                client_id: clientId,
                scope: 'openid email profile',
                callback: (response: { access_token: string; error?: string }) => {
                    isLoading.value = false
                    if (response.error) {
                        error.value = response.error
                        reject(new Error(response.error))
                        return
                    }
                    if (response.access_token) {
                        resolve(response.access_token)
                    } else {
                        const err = new Error('No access token received')
                        error.value = err.message
                        reject(err)
                    }
                }
            })

            tokenClient.requestAccessToken()
        })
    }

    // Initialize on mount
    onMounted(() => {
        initializeGoogle().catch((err) => {
            console.error('Google OAuth initialization error:', err)
        })
    })

    return {
        isGoogleLoaded,
        isLoading,
        error,
        initializeGoogle,
        signInWithGoogle
    }
}

