<template>
  <div class="min-h-screen flex items-center justify-center bg-gradient-to-br from-purple-600 via-indigo-500 to-purple-500 px-4 sm:px-6 lg:px-8 relative overflow-hidden">
    <!-- Decorative Background Elements -->
    <div class="absolute inset-0 opacity-10">
      <!-- Top left wavy pattern -->
      <svg class="absolute top-0 left-0 w-96 h-96" viewBox="0 0 400 400">
        <path d="M 20 200 Q 60 160, 100 200 T 180 200 T 260 200 T 340 200" stroke="white" stroke-width="3" fill="none"/>
        <path d="M 20 240 Q 60 200, 100 240 T 180 240 T 260 240 T 340 240" stroke="white" stroke-width="3" fill="none"/>
        <path d="M 20 280 Q 60 240, 100 280 T 180 280 T 260 280 T 340 280" stroke="white" stroke-width="3" fill="none"/>
      </svg>

      <!-- Bottom right pattern -->
      <svg class="absolute bottom-0 right-0 w-96 h-96" viewBox="0 0 400 400">
        <path d="M 60 100 Q 100 60, 140 100 T 220 100 T 300 100 T 380 100" stroke="white" stroke-width="3" fill="none"/>
        <path d="M 60 140 Q 100 100, 140 140 T 220 140 T 300 140 T 380 140" stroke="white" stroke-width="3" fill="none"/>
        <path d="M 60 180 Q 100 140, 140 180 T 220 180 T 300 180 T 380 180" stroke="white" stroke-width="3" fill="none"/>
      </svg>

      <!-- Decorative dots and circles -->
      <div class="absolute top-20 left-1/4 w-4 h-4 bg-white rounded-full"></div>
      <div class="absolute top-32 right-1/3 w-3 h-3 bg-white rounded-full"></div>
      <div class="absolute bottom-32 left-1/3 w-3 h-3 bg-white rounded-full"></div>
      <div class="absolute bottom-20 right-1/4 w-4 h-4 bg-white rounded-full"></div>
      <div class="absolute top-1/3 left-16 w-16 h-16 border-2 border-white rounded-full"></div>
      <div class="absolute bottom-1/3 right-20 w-12 h-12 border-2 border-white rounded-full"></div>

      <!-- Plus signs -->
      <div class="absolute top-16 right-1/4 text-white text-4xl font-light">+</div>
      <div class="absolute bottom-24 left-20 text-white text-3xl font-light">+</div>
    </div>

    <div class="max-w-md w-full relative z-10">
      <!-- Card Container -->
      <div class="bg-white rounded-3xl shadow-2xl p-8 sm:p-12 space-y-8">
        <!-- Illustration Section -->
        <div class="flex justify-center">
          <div class="w-48 h-48 flex items-center justify-center">
            <!-- Notebook with notes illustration -->
            <svg viewBox="0 0 200 200" class="w-full h-full">
              <!-- Main notebook -->
              <rect x="50" y="30" width="100" height="140" rx="4" fill="#F9FAFB" stroke="#6366F1" stroke-width="2.5"/>
              <!-- Notebook binding -->
              <rect x="50" y="30" width="8" height="140" rx="2" fill="#4F46E5"/>
              <!-- Notebook pages/lines -->
              <line x1="65" y1="50" x2="140" y2="50" stroke="#E5E7EB" stroke-width="1.5"/>
              <line x1="65" y1="65" x2="140" y2="65" stroke="#E5E7EB" stroke-width="1.5"/>
              <line x1="65" y1="80" x2="135" y2="80" stroke="#E5E7EB" stroke-width="1.5"/>
              <line x1="65" y1="95" x2="130" y2="95" stroke="#E5E7EB" stroke-width="1.5"/>
              <line x1="65" y1="110" x2="140" y2="110" stroke="#E5E7EB" stroke-width="1.5"/>
              <line x1="65" y1="125" x2="125" y2="125" stroke="#E5E7EB" stroke-width="1.5"/>
              <!-- Sticky note 1 (top right) -->
              <rect x="120" y="20" width="50" height="45" rx="3" fill="#FEF3C7" stroke="#F59E0B" stroke-width="2" transform="rotate(8 145 42.5)"/>
              <line x1="128" y1="32" x2="158" y2="32" stroke="#F59E0B" stroke-width="1.5"/>
              <line x1="128" y1="40" x2="155" y2="40" stroke="#F59E0B" stroke-width="1.5"/>
              <!-- Sticky note 2 (bottom left) -->
              <rect x="20" y="130" width="45" height="40" rx="3" fill="#DBEAFE" stroke="#3B82F6" stroke-width="2" transform="rotate(-12 42.5 150)"/>
              <line x1="28" y1="142" x2="58" y2="142" stroke="#3B82F6" stroke-width="1.5"/>
              <line x1="28" y1="150" x2="55" y2="150" stroke="#3B82F6" stroke-width="1.5"/>
              <!-- Pen/pencil -->
              <rect x="155" y="145" width="25" height="4" rx="2" fill="#6366F1" transform="rotate(45 167.5 147)"/>
              <circle cx="167" cy="147" r="3" fill="#818CF8"/>
              <!-- Decorative elements -->
              <circle cx="35" cy="50" r="3" fill="#A5B4FC" opacity="0.6"/>
              <circle cx="170" cy="80" r="2.5" fill="#C7D2FE" opacity="0.6"/>
              <circle cx="165" cy="125" r="2" fill="#818CF8" opacity="0.5"/>
            </svg>
          </div>
        </div>

        <!-- Welcome Text -->
        <div class="text-center space-y-3">
          <h1 class="text-4xl font-extrabold text-gray-900">Hello</h1>
          <p class="text-sm text-gray-600 px-4">
            Welcome to Notes App, where you manage your daily tasks
          </p>
        </div>

        <!-- Action Buttons -->
        <div class="space-y-4">
          <button
            @click="goToLogin"
            class="w-full flex justify-center py-4 px-6 border border-transparent rounded-full text-base font-medium text-white bg-gradient-to-r from-purple-600 to-indigo-600 hover:from-purple-700 hover:to-indigo-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-purple-500 transition-all duration-200 shadow-lg hover:shadow-xl"
          >
            Login
          </button>
          <button
            @click="goToRegister"
            class="w-full flex justify-center py-4 px-6 border-2 border-purple-600 rounded-full text-base font-medium text-purple-600 bg-white hover:bg-purple-50 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-purple-500 transition-all duration-200 shadow-md hover:shadow-lg"
          >
            Sign Up
          </button>
        </div>

        <!-- Social Login Section -->
        <div class="pt-4">
          <div class="relative">
            <div class="absolute inset-0 flex items-center">
              <div class="w-full border-t border-gray-200"></div>
            </div>
            <div class="relative flex justify-center text-sm">
              <span class="px-4 bg-white text-gray-500">Or continue with</span>
            </div>
          </div>

          <div class="mt-6">
            <!-- Error Display -->
            <div v-if="authStore.error || googleError" class="mb-4 bg-red-50 border border-red-200 text-red-700 px-4 py-3 rounded-xl text-sm" role="alert">
              <span>{{ authStore.error || googleError }}</span>
            </div>

            <!-- Google Sign Up Button -->
            <button
              @click="handleSocialLogin('google')"
              :disabled="authStore.isLoading || isGoogleLoading"
              class="w-full flex items-center justify-center py-4 px-6 border-2 border-gray-300 rounded-full text-base font-medium text-gray-700 bg-white hover:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-gray-500 disabled:opacity-50 disabled:cursor-not-allowed transition-all duration-200 shadow-sm hover:shadow-md"
              aria-label="Sign up with Google"
            >
              <svg class="w-5 h-5 mr-3" viewBox="0 0 24 24">
                <path fill="#4285F4" d="M22.56 12.25c0-.78-.07-1.53-.2-2.25H12v4.26h5.92c-.26 1.37-1.04 2.53-2.21 3.31v2.77h3.57c2.08-1.92 3.28-4.74 3.28-8.09z"/>
                <path fill="#34A853" d="M12 23c2.97 0 5.46-.98 7.28-2.66l-3.57-2.77c-.98.66-2.23 1.06-3.71 1.06-2.86 0-5.29-1.93-6.16-4.53H2.18v2.84C3.99 20.53 7.7 23 12 23z"/>
                <path fill="#FBBC05" d="M5.84 14.09c-.22-.66-.35-1.36-.35-2.09s.13-1.43.35-2.09V7.07H2.18C1.43 8.55 1 10.22 1 12s.43 3.45 1.18 4.93l2.85-2.22.81-.62z"/>
                <path fill="#EA4335" d="M12 5.38c1.62 0 3.06.56 4.21 1.64l3.15-3.15C17.45 2.09 14.97 1 12 1 7.7 1 3.99 3.47 2.18 7.07l3.66 2.84c.87-2.6 3.3-4.53 6.16-4.53z"/>
              </svg>
              <span v-if="authStore.isLoading || isGoogleLoading">Signing in...</span>
              <span v-else>Sign up with Google</span>
            </button>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { useGoogleAuth } from '@/composables/useGoogleAuth'

const router = useRouter()
const authStore = useAuthStore()
const { signInWithGoogle, initializeGoogle, isLoading: isGoogleLoading, error: googleError } = useGoogleAuth()

// Initialize Google OAuth on component mount
onMounted(async () => {
  try {
    await initializeGoogle()
  } catch (error) {
    console.error('Failed to initialize Google OAuth:', error)
  }
})

const goToLogin = () => {
  router.push('/login')
}

const goToRegister = () => {
  router.push('/register')
}

const handleSocialLogin = async (provider: string) => {
  if (provider !== 'google') {
    console.log(`Social login with ${provider} - Not yet implemented`)
    return
  }

  authStore.clearError()
  
  try {
    // Get access token from Google
    const accessToken = await signInWithGoogle()
    
    // Send token to backend for verification and user creation/login
    const success = await authStore.loginWithGoogle(accessToken)
    if (success) {
      router.push('/notes')
    }
  } catch (error: any) {
    // Error is already set by signInWithGoogle or loginWithGoogle
    console.error('Google login error:', error)
  }
}
</script>
