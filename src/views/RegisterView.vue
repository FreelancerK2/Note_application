<template>
  <div class="min-h-screen flex">
    <!-- Left Side - Purple Background with Welcome Message -->
    <div class="hidden lg:flex lg:w-1/2 bg-gradient-to-br from-indigo-600 via-purple-500 to-purple-600 relative overflow-hidden">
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
          Join us today!
        </h1>
        <p class="text-xl text-purple-100 leading-relaxed">
          Create your account to get started and manage your daily notes.
        </p>
      </div>
    </div>

    <!-- Right Side - Register Form -->
    <div class="w-full lg:w-1/2 flex items-center justify-center px-6 sm:px-12 lg:px-16 bg-gray-50">
      <div class="w-full max-w-md">
        <!-- Register Header -->
        <div class="mb-8">
          <h2 class="text-4xl font-bold text-gray-800 mb-2">sign Up</h2>
        </div>

        <!-- Error Display -->
        <div v-if="authStore.error" class="mb-6 bg-red-50 border border-red-200 text-red-700 px-4 py-3 rounded-xl" role="alert">
          <span class="block text-sm">{{ authStore.error }}</span>
        </div>

        <!-- Register Form -->
        <form @submit.prevent="handleRegister" class="space-y-6">
          <!-- Name Input -->
          <div>
            <div class="relative">
              <div class="absolute inset-y-0 left-0 pl-4 flex items-center pointer-events-none">
                <svg class="h-5 w-5 text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z"/>
                </svg>
              </div>
              <input
                id="name"
                v-model="form.name"
                name="name"
                type="text"
                required
                maxlength="100"
                class="block w-full pl-12 pr-4 py-4 border border-gray-300 rounded-full placeholder-gray-400 text-gray-900 focus:outline-none focus:ring-2 focus:ring-purple-500 focus:border-transparent sm:text-sm bg-white"
                placeholder="Full name"
              />
            </div>
          </div>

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
                maxlength="255"
                class="block w-full pl-12 pr-4 py-4 border border-gray-300 rounded-full placeholder-gray-400 text-gray-900 focus:outline-none focus:ring-2 focus:ring-purple-500 focus:border-transparent sm:text-sm bg-white"
                placeholder="Email address"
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
                minlength="8"
                maxlength="128"
                class="block w-full pl-12 pr-12 py-4 border border-gray-300 rounded-full placeholder-gray-400 text-gray-900 focus:outline-none focus:ring-2 focus:ring-purple-500 focus:border-transparent sm:text-sm bg-white"
                placeholder="Password"
              />
              <button
                type="button"
                @click="showPassword = !showPassword"
                class="absolute inset-y-0 right-0 pr-4 flex items-center justify-center text-black hover:text-gray-900 focus:outline-none z-20 cursor-pointer"
                aria-label="Toggle password visibility"
              >
                <svg v-if="showPassword" class="h-5 w-5" fill="none" stroke="currentColor" viewBox="0 0 24 24" stroke-width="2">
                  <path stroke-linecap="round" stroke-linejoin="round" d="M13.875 18.825A10.05 10.05 0 0112 19c-4.478 0-8.268-2.943-9.543-7a9.97 9.97 0 011.563-3.029m5.858.908a3 3 0 114.243 4.243M9.878 9.878l4.242 4.242M9.88 9.88l-3.29-3.29m7.532 7.532l3.29 3.29M3 3l3.59 3.59m0 0A9.953 9.953 0 0112 5c4.478 0 8.268 2.943 9.543 7a10.025 10.025 0 01-4.132 5.411m0 0L21 21"/>
                </svg>
                <svg v-else class="h-5 w-5" fill="none" stroke="currentColor" viewBox="0 0 24 24" stroke-width="2">
                  <path stroke-linecap="round" stroke-linejoin="round" d="M15 12a3 3 0 11-6 0 3 3 0 016 0z"/>
                  <path stroke-linecap="round" stroke-linejoin="round" d="M2.458 12C3.732 7.943 7.523 5 12 5c4.478 0 8.268 2.943 9.542 7-1.274 4.057-5.064 7-9.542 7-4.477 0-8.268-2.943-9.542-7z"/>
                </svg>
              </button>
            </div>
            <p class="mt-2 text-xs text-gray-500 pl-4">Must be at least 8 characters</p>
          </div>

          <!-- Terms Checkbox -->
          <div class="flex items-start">
            <input
              id="terms"
              name="terms"
              type="checkbox"
              required
              class="h-4 w-4 text-purple-600 focus:ring-purple-500 border-gray-300 rounded mt-1"
            />
            <label for="terms" class="ml-2 block text-sm text-gray-700">
              I agree to the <a href="#" class="text-purple-600 hover:text-purple-700">Terms and Conditions</a>
            </label>
          </div>

          <!-- Submit Button -->
          <button
            type="submit"
            :disabled="authStore.isLoading"
            class="w-full flex justify-center py-4 px-6 border border-transparent rounded-full text-base font-medium text-white bg-gradient-to-r from-purple-600 to-indigo-600 hover:from-purple-700 hover:to-indigo-700 focus:outline-none focus:ring-2 focus:ring-offset-2 focus:ring-purple-500 disabled:opacity-50 disabled:cursor-not-allowed transition-all duration-200 shadow-lg hover:shadow-xl"
          >
            <span v-if="authStore.isLoading">Creating account...</span>
            <span v-else>Sign Up</span>
          </button>
        </form>

        <!-- Sign In Link -->
        <div class="text-center mt-8">
          <p class="text-sm text-gray-600">
            Already have an account?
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
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

const router = useRouter()
const authStore = useAuthStore()

const form = reactive({
  name: '',
  email: '',
  password: ''
})

const showPassword = ref(false)

const handleRegister = async () => {
  authStore.clearError()
  const success = await authStore.register(form)
  if (success) {
    router.push('/notes')
  }
}
</script>
