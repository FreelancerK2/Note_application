import { defineStore } from 'pinia'
import { ref, computed } from 'vue'
import type { User, LoginDto, RegisterDto, UpdateProfileDto, ChangePasswordDto, ForgotPasswordDto } from '@/types'
import { authApi } from '@/services/api'

export const useAuthStore = defineStore('auth', () => {
  const user = ref<User | null>(null)
  const token = ref<string | null>(localStorage.getItem('token'))
  const isLoading = ref(false)
  const error = ref<string | null>(null)

  const isAuthenticated = computed(() => !!token.value && !!user.value)

  const login = async (credentials: LoginDto) => {
    try {
      isLoading.value = true
      error.value = null
      const userData = await authApi.login(credentials)
      user.value = userData
      if (userData.token) {
        token.value = userData.token
        localStorage.setItem('token', userData.token)
      }
      return true
    } catch (err: any) {
      // Handle both axios errors (real API) and plain Error objects (mock API)
      error.value = err.response?.data?.message || err.message || 'Login failed'
      return false
    } finally {
      isLoading.value = false
    }
  }

  const loginWithGoogle = async (accessToken?: string) => {
    try {
      isLoading.value = true
      error.value = null
      // If accessToken is provided, use it; otherwise the API will handle the flow
      // For mock API, accessToken is optional; for real API, it's required
      const userData = await authApi.loginWithGoogle(accessToken || '')
      user.value = userData
      if (userData.token) {
        token.value = userData.token
        localStorage.setItem('token', userData.token)
      }
      return true
    } catch (err: any) {
      // Handle both axios errors (real API) and plain Error objects (mock API)
      const errorMessage = err.response?.data?.message || err.message || 'Google login failed'
      error.value = errorMessage
      console.error('Google login error:', err)
      return false
    } finally {
      isLoading.value = false
    }
  }

  const register = async (data: RegisterDto) => {
    try {
      isLoading.value = true
      error.value = null
      const userData = await authApi.register(data)
      user.value = userData
      if (userData.token) {
        token.value = userData.token
        localStorage.setItem('token', userData.token)
      }
      return true
    } catch (err: any) {
      // Handle both axios errors (real API) and plain Error objects (mock API)
      error.value = err.response?.data?.message || err.message || 'Registration failed'
      return false
    } finally {
      isLoading.value = false
    }
  }

  const logout = async () => {
    try {
      await authApi.logout()
    } catch (err) {
      console.error('Logout error:', err)
    } finally {
      user.value = null
      token.value = null
      localStorage.removeItem('token')
    }
  }

  const clearError = () => {
    error.value = null
  }

  const updateProfile = async (data: UpdateProfileDto) => {
    try {
      isLoading.value = true
      error.value = null
      const updatedUser = await authApi.updateProfile(data)
      user.value = updatedUser
      return true
    } catch (err: any) {
      error.value = err.response?.data?.message || err.message || 'Failed to update profile'
      return false
    } finally {
      isLoading.value = false
    }
  }

  const changePassword = async (data: ChangePasswordDto) => {
    try {
      isLoading.value = true
      error.value = null
      await authApi.changePassword(data)
      return true
    } catch (err: any) {
      error.value = err.response?.data?.message || err.message || 'Failed to change password'
      return false
    } finally {
      isLoading.value = false
    }
  }

  const uploadProfileImage = async (file: File) => {
    try {
      isLoading.value = true
      error.value = null
      const updatedUser = await authApi.uploadProfileImage(file)
      user.value = updatedUser
      return true
    } catch (err: any) {
      console.error('Profile image upload error:', err)
      // Try to extract error message from different response formats
      const errorMessage = err.response?.data?.message
        || err.response?.data?.error
        || err.response?.data?.details
        || err.message
        || 'Failed to upload image'
      error.value = errorMessage
      console.error('Error message:', errorMessage)
      return false
    } finally {
      isLoading.value = false
    }
  }

  const fetchCurrentUser = async () => {
    if (!token.value) {
      console.log('[AuthStore] No token found, cannot fetch current user')
      return false
    }
    try {
      isLoading.value = true
      error.value = null
      console.log('[AuthStore] Fetching current user with token:', token.value.substring(0, 20) + '...')
      const userData = await authApi.getCurrentUser()
      user.value = userData
      console.log('[AuthStore] Successfully fetched current user:', userData.email)
      return true
    } catch (err: any) {
      console.error('[AuthStore] Error fetching current user:', err)
      // If using mock API, don't clear token on failure - it might be a temporary issue
      // Only clear token if it's explicitly an authentication error
      const errorMessage = err.response?.data?.message || err.message || ''
      if (errorMessage.includes('Unauthorized') || err.response?.status === 401) {
        console.warn('[AuthStore] Authentication failed, clearing token')
        token.value = null
        localStorage.removeItem('token')
      } else {
        console.warn('[AuthStore] Error fetching user but keeping token (might be temporary):', errorMessage)
      }
      error.value = null // Don't show error on silent failure
      return false
    } finally {
      isLoading.value = false
    }
  }

  const forgotPassword = async (data: ForgotPasswordDto) => {
    try {
      isLoading.value = true
      error.value = null
      await authApi.forgotPassword(data)
      return true
    } catch (err: any) {
      // Handle both axios errors (real API) and plain Error objects (mock API)
      error.value = err.response?.data?.message || err.message || 'Failed to send password reset email'
      return false
    } finally {
      isLoading.value = false
    }
  }

  return {
    user,
    token,
    isLoading,
    error,
    isAuthenticated,
    login,
    loginWithGoogle,
    register,
    logout,
    clearError,
    updateProfile,
    changePassword,
    uploadProfileImage,
    fetchCurrentUser,
    forgotPassword
  }
})
