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
          Reset your password
        </h1>
        <p class="text-xl text-purple-100 leading-relaxed">
          Enter your email address and we'll send you a link to reset your password.
        </p>
      </div>
    </div>

    <!-- Right Side - Forgot Password Form -->
    <div class="w-full lg:w-1/2 flex items-center justify-center px-6 sm:px-12 lg:px-16 bg-gray-50">
      <div class="w-full max-w-md">
        <!-- Header -->
        <div class="mb-8">
          <h2 class="text-4xl font-bold text-gray-800 mb-2">Forgot Password</h2>
          <p class="text-gray-600 mt-2">Enter your email address and we'll send you instructions to reset your password.</p>
        </div>

        <!-- Success Message -->
        <div v-if="isSuccess" class="mb-6 bg-green-50 border border-green-200 text-green-700 px-4 py-3 rounded-xl" role="alert">
          <div class="flex items-start">
            <svg class="h-5 w-5 text-green-400 mr-2 mt-0.5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12l2 2 4-4m6 2a9 9 0 11-18 0 9 9 0 0118 0z"/>
            </svg>
            <div>
              <p class="font-medium">Email sent!</p>
              <p class="text-sm mt-1">If an account exists with that email, you'll receive password reset instructions shortly.</p>
            </div>
          </div>
        </div>

        <!-- Error Display -->
        <div v-if="authStore.error && !isSuccess" class="mb-6 bg-red-50 border border-red-200 text-red-700 px-4 py-3 rounded-xl" role="alert">
          <span class="block text-sm">{{ authStore.error }}</span>
        </div>

        <!-- Forgot Password Form -->
        <form v-if="!isSuccess" @submit.prevent="handleForgotPassword" class="space-y-6">
          <!-- Email Input -->
          <div>
            <div class="relative">
              <div class="absolute inset-y-0 left-0 pl-4 flex items-center pointer-events-none">
                <svg class="h-5 w-5 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 8l7.89 5.26a2 2 0 002.22 0L21 8M5 19h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z"/>
                </svg>
              </div>
              <input
                id="email"
                v-model="form.email"
                name="email"
                type="email"
                required
                class="block w-full pl-12 pr-4 py-4 border border-gray-300 rounded-full placeholder-gray-400 text-gray-900 focus:outline-none focus:ring-2 focus:ring-purple-500 focus:border-transparent sm:text-sm bg-white"
                placeholder="Email address"
              />
            </div>
          </div>

          <!-- Submit Button -->
          <button
            type="submit"
            :disabled="authStore.isLoading"
            class="w-full flex justify-center py-4 px-6 border border-transparent rounded-full text-base font-medium text-white bg-gradient-to-r from-purple-600 to-indigo-600 hover:from-purple-700 hover:to-indigo-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-purple-500 disabled:opacity-50 disabled:cursor-not-allowed transition-all duration-200 shadow-lg hover:shadow-xl"
          >
            <span v-if="authStore.isLoading">Sending...</span>
            <span v-else>Send Reset Link</span>
          </button>
        </form>

        <!-- Back to Login Link -->
        <div class="text-center mt-8">
          <p class="text-sm text-gray-600">
            Remember your password?
            <router-link to="/login" class="font-medium text-purple-600 hover:text-purple-700">
              Sign In
            </router-link>
          </p>
        </div>
      </div>
    </div>
  </div>
</template>

<script setup lang="ts">
import { reactive, ref } from 'vue'
import { useAuthStore } from '@/stores/auth'

const authStore = useAuthStore()

const form = reactive({
  email: ''
})

const isSuccess = ref(false)

const handleForgotPassword = async () => {
  authStore.clearError()
  const success = await authStore.forgotPassword(form)
  if (success) {
    isSuccess.value = true
  }
}
</script>

