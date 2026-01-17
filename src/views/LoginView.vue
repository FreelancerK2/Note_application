<template>
  <div class="min-h-screen flex">
    <!-- Left Side - Purple Background with Welcome Message -->
    <div class="hidden lg:flex lg:w-1/2 bg-gradient-to-br from-purple-600 via-purple-500 to-indigo-600 relative overflow-hidden">
      <!-- Decorative wavy patterns -->
      <div class="absolute inset-0 opacity-20">
        <!-- Top left wavy pattern -->
        <svg class="absolute top-0 left-0 w-64 h-64" viewBox="0 0 200 200">
          <path d="M 20 100 Q 40 80, 60 100 T 100 100 T 140 100 T 180 100" stroke="white" stroke-width="2" fill="none"/>
          <path d="M 20 120 Q 40 100, 60 120 T 100 120 T 140 120 T 180 120" stroke="white" stroke-width="2" fill="none"/>
          <path d="M 20 140 Q 40 120, 60 140 T 100 140 T 140 140 T 180 140" stroke="white" stroke-width="2" fill="none"/>
        </svg>

        <!-- Bottom right wavy pattern -->
        <svg class="absolute bottom-0 right-0 w-96 h-96" viewBox="0 0 400 400">
          <path d="M 0 200 Q 50 150, 100 200 T 200 200 T 300 200 T 400 200" stroke="white" stroke-width="3" fill="none"/>
          <path d="M 0 240 Q 50 190, 100 240 T 200 240 T 300 240 T 400 240" stroke="white" stroke-width="3" fill="none"/>
          <path d="M 0 280 Q 50 230, 100 280 T 200 280 T 300 280 T 400 280" stroke="white" stroke-width="3" fill="none"/>
          <path d="M 0 320 Q 50 270, 100 320 T 200 320 T 300 320 T 400 320" stroke="white" stroke-width="3" fill="none"/>
        </svg>

        <!-- Decorative elements -->
        <div class="absolute top-20 left-40 w-3 h-3 bg-white rounded-full"></div>
        <div class="absolute top-32 left-52 w-2 h-2 bg-white rounded-full"></div>
        <div class="absolute top-1/4 right-32 w-4 h-4 bg-white rounded-full"></div>
        <div class="absolute bottom-1/4 left-24 w-2 h-2 bg-white rounded-full"></div>
        <div class="absolute bottom-32 right-48 w-3 h-3 bg-white rounded-full"></div>

        <!-- Plus signs -->
        <div class="absolute top-12 right-24 text-white text-3xl font-light">+</div>
        <div class="absolute bottom-24 left-32 text-white text-4xl font-light">+</div>

        <!-- Circles -->
        <div class="absolute top-1/3 left-20 w-12 h-12 border-2 border-white rounded-full"></div>
        <div class="absolute bottom-1/3 right-20 w-8 h-8 border-2 border-white rounded-full"></div>

        <!-- Dotted line -->
        <div class="absolute top-1/2 right-16">
          <div class="flex flex-col gap-2">
            <div class="w-2 h-2 bg-white rounded-full"></div>
            <div class="w-2 h-2 bg-white rounded-full"></div>
            <div class="w-2 h-2 bg-white rounded-full"></div>
            <div class="w-2 h-2 bg-white rounded-full"></div>
            <div class="w-2 h-2 bg-white rounded-full"></div>
            <div class="w-2 h-2 bg-white rounded-full"></div>
          </div>
        </div>
      </div>

      <!-- Welcome Content -->
      <div class="relative z-10 flex flex-col justify-center px-12 xl:px-20">
        <h1 class="text-5xl xl:text-6xl font-bold text-white mb-6 leading-tight">
          Welcome back!
        </h1>
        <p class="text-xl text-purple-100 leading-relaxed">
          You can sign in to access with your existing account.
        </p>
      </div>
    </div>

    <!-- Right Side - Login Form -->
    <div class="w-full lg:w-1/2 flex items-center justify-center px-6 sm:px-12 lg:px-16 bg-gray-50">
      <div class="w-full max-w-md">
        <!-- Login Header -->
        <div class="mb-8">
          <h2 class="text-4xl font-bold text-gray-800 mb-2">sign In</h2>
        </div>

        <!-- Error Display -->
        <div v-if="authStore.error || googleError" class="mb-6 bg-red-50 border border-red-200 text-red-700 px-4 py-3 rounded-xl" role="alert">
          <span class="block text-sm">{{ authStore.error || googleError }}</span>
        </div>

        <!-- Login Form -->
        <form @submit.prevent="handleLogin" class="space-y-6">
          <!-- Email/Username Input -->
          <div>
            <div class="relative">
              <div class="absolute inset-y-0 left-0 pl-4 flex items-center pointer-events-none">
                <svg class="h-5 w-5 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z"/>
                </svg>
              </div>
              <input
                id="email"
                v-model="form.email"
                name="email"
                type="email"
                required
                class="block w-full pl-12 pr-4 py-4 border border-gray-300 rounded-full placeholder-gray-400 text-gray-900 focus:outline-none focus:ring-2 focus:ring-purple-500 focus:border-transparent sm:text-sm bg-white"
                placeholder="Username or email"
              />
            </div>
          </div>

          <!-- Password Input -->
          <div>
            <div class="relative">
              <div class="absolute inset-y-0 left-0 pl-4 flex items-center pointer-events-none">
                <svg class="h-5 w-5 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 15v2m-6 4h12a2 2 0 002-2v-6a2 2 0 00-2-2H6a2 2 0 00-2 2v6a2 2 0 002 2zm10-10V7a4 4 0 00-8 0v4h8z"/>
                </svg>
              </div>
              <input
                id="password"
                v-model="form.password"
                name="password"
                :type="showPassword ? 'text' : 'password'"
                required
                class="block w-full pl-12 pr-12 py-4 border border-gray-300 rounded-full placeholder-gray-400 text-gray-900 focus:outline-none focus:ring-2 focus:ring-purple-500 focus:border-transparent sm:text-sm bg-white"
                placeholder="Password"
              />
              <button
                type="button"
                @click="showPassword = !showPassword"
                class="absolute inset-y-0 right-0 pr-4 flex items-center text-gray-400 hover:text-gray-600 focus:outline-none"
                tabindex="-1"
              >
                <svg v-if="showPassword" class="h-5 w-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13.875 18.825A10.05 10.05 0 0112 19c-4.478 0-8.268-2.943-9.543-7a9.97 9.97 0 011.563-3.029m5.858.908a3 3 0 114.243 4.243M9.878 9.878l4.242 4.242M9.88 9.88l-3.29-3.29m7.532 7.532l3.29 3.29M3 3l3.59 3.59m0 0A9.953 9.953 0 0112 5c4.478 0 8.268 2.943 9.543 7a10.025 10.025 0 01-4.132 5.411m0 0L21 21"/>
                </svg>
                <svg v-else class="h-5 w-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 12a3 3 0 11-6 0 3 3 0 016 0z"/>
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M2.458 12C3.732 7.943 7.523 5 12 5c4.478 0 8.268 2.943 9.542 7-1.274 4.057-5.064 7-9.542 7-4.477 0-8.268-2.943-9.542-7z"/>
                </svg>
              </button>
            </div>
          </div>

          <!-- Remember Me & Forgot Password -->
          <div class="flex items-center justify-between">
            <div class="flex items-center">
              <input
                id="remember-me"
                name="remember-me"
                type="checkbox"
                class="h-4 w-4 text-purple-600 focus:ring-purple-500 border-gray-300 rounded"
              />
              <label for="remember-me" class="ml-2 block text-sm text-gray-700">
                Remember me
              </label>
            </div>

            <div class="text-sm">
              <router-link
                to="/forgot-password"
                class="font-medium text-gray-600 hover:text-purple-600 transition-colors"
              >
                Forgot password?
              </router-link>
            </div>
          </div>

          <!-- Submit Button -->
          <button
            type="submit"
            :disabled="authStore.isLoading"
            class="w-full flex justify-center py-4 px-6 border border-transparent rounded-full text-base font-medium text-white bg-gradient-to-r from-purple-600 to-indigo-600 hover:from-purple-700 hover:to-indigo-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-purple-500 disabled:opacity-50 disabled:cursor-not-allowed transition-all duration-200 shadow-lg hover:shadow-xl"
          >
            <span v-if="authStore.isLoading">Signing in...</span>
            <span v-else>Sign In</span>
          </button>
        </form>

        <!-- Divider -->
        <div class="mt-6 mb-6">
          <div class="relative">
            <div class="absolute inset-0 flex items-center">
              <div class="w-full border-t border-gray-300"></div>
            </div>
            <div class="relative flex justify-center text-sm">
              <span class="px-4 bg-gray-50 text-gray-500">Or continue with</span>
            </div>
          </div>
        </div>

        <!-- Google OAuth Button -->
        <button
          type="button"
          @click="handleGoogleLogin"
          :disabled="authStore.isLoading || isGoogleLoading"
          class="w-full flex items-center justify-center py-4 px-6 border-2 border-gray-300 rounded-full text-base font-medium text-gray-700 bg-white hover:bg-gray-50 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-gray-500 disabled:opacity-50 disabled:cursor-not-allowed transition-all duration-200 shadow-sm hover:shadow-md"
        >
          <svg class="w-5 h-5 mr-3" viewBox="0 0 24 24">
            <path fill="#4285F4" d="M22.56 12.25c0-.78-.07-1.53-.2-2.25H12v4.26h5.92c-.26 1.37-1.04 2.53-2.21 3.31v2.77h3.57c2.08-1.92 3.28-4.74 3.28-8.09z"/>
            <path fill="#34A853" d="M12 23c2.97 0 5.46-.98 7.28-2.66l-3.57-2.77c-.98.66-2.23 1.06-3.71 1.06-2.86 0-5.29-1.93-6.16-4.53H2.18v2.84C3.99 20.53 7.7 23 12 23z"/>
            <path fill="#FBBC05" d="M5.84 14.09c-.22-.66-.35-1.36-.35-2.09s.13-1.43.35-2.09V7.07H2.18C1.43 8.55 1 10.22 1 12s.43 3.45 1.18 4.93l2.85-2.22.81-.62z"/>
            <path fill="#EA4335" d="M12 5.38c1.62 0 3.06.56 4.21 1.64l3.15-3.15C17.45 2.09 14.97 1 12 1 7.7 1 3.99 3.47 2.18 7.07l3.66 2.84c.87-2.6 3.3-4.53 6.16-4.53z"/>
          </svg>
          <span v-if="authStore.isLoading || isGoogleLoading">Signing in...</span>
          <span v-else>Sign in with Google</span>
        </button>

        <!-- Sign Up Link -->
        <div class="text-center mt-8">
          <p class="text-sm text-gray-600">
            New here?
            <router-link to="/register" class="font-medium text-purple-600 hover:text-purple-700">
              Create an Account
            </router-link>
          </p>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { reactive, ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import { useGoogleAuth } from '@/composables/useGoogleAuth'

const router = useRouter()
const authStore = useAuthStore()
const { signInWithGoogle, initializeGoogle, isLoading: isGoogleLoading, error: googleError } = useGoogleAuth()

const form = reactive({
  email: '',
  password: ''
})

const showPassword = ref(false)

// Initialize Google OAuth on component mount
onMounted(async () => {
  try {
    await initializeGoogle()
  } catch (error) {
    console.error('Failed to initialize Google OAuth:', error)
  }
})

const handleLogin = async () => {
  authStore.clearError()
  const success = await authStore.login(form)
  if (success) {
    router.push('/notes')
  }
}

const handleGoogleLogin = async () => {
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
