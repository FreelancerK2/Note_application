
import { createRouter, createWebHistory } from 'vue-router'
import type { RouteRecordRaw } from 'vue-router'
import { useAuthStore } from '@/stores/auth'

const routes: RouteRecordRaw[] = [
    {
        path: '/',
        name: 'welcome',
        component: () => import('@/views/WelcomeView.vue'),
        meta: { requiresGuest: true, title: 'Welcome' }
    },
    {
        path: '/login',
        name: 'login',
        component: () => import('@/views/LoginView.vue'),
        meta: { requiresGuest: true, title: 'Login' }
    },
    {
        path: '/register',
        name: 'register',
        component: () => import('@/views/RegisterView.vue'),
        meta: { requiresGuest: true, title: 'Register' }
    },
    {
        path: '/forgot-password',
        name: 'forgot-password',
        component: () => import('@/views/ForgotPasswordView.vue'),
        meta: { requiresGuest: true, title: 'Forgot Password' }
    },
    {
        path: '/notes',
        name: 'notes',
        component: () => import('@/views/NotesView.vue'),
        meta: { requiresAuth: true, title: 'My Notes' }
    }
]

const router = createRouter({
    history: createWebHistory(),
    routes
})

router.beforeEach(async (to, _from, next) => {
    const authStore = useAuthStore()

    // If we have a token but no user, try to restore the user
    if (authStore.token && !authStore.user) {
        await authStore.fetchCurrentUser()
    }

    const isAuthenticated = authStore.isAuthenticated

    // Update page title
    document.title = `${to.meta.title || 'Notes App'} | Notes Application`

    if (to.meta.requiresAuth && !isAuthenticated) {
        // Redirect unauthenticated users to welcome page
        next('/')
    } else if (to.meta.requiresGuest && isAuthenticated) {
        // Redirect authenticated users to notes page
        next('/notes')
    } else {
        next()
    }
})

export default router
