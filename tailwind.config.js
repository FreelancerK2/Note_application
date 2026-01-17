/** @type {import('tailwindcss').Config} */
export default {
    content: [
        "./index.html",
        "./src/**/*.{vue,js,ts,jsx,tsx}",
    ],
    darkMode: 'class', // Enable dark mode with class strategy
    theme: {
        extend: {
            colors: {
                // Modern dark mode color palette
                dark: {
                    bg: '#0f0f0f',
                    'bg-secondary': '#1a1a1a',
                    card: '#1e1e1e',
                    'card-hover': '#252525',
                    hover: '#2a2a2a',
                    border: '#333333',
                    text: '#f5f5f5',
                    'text-secondary': '#a3a3a3',
                    'text-muted': '#737373',
                    sidebar: '#161616',
                },
                // Flat structure for easier access
                'dark-bg': '#0f0f0f',
                'dark-bg-secondary': '#1a1a1a',
                'dark-card': '#1e1e1e',
                'dark-card-hover': '#252525',
                'dark-hover': '#2a2a2a',
                'dark-border': '#333333',
                'dark-text': '#f5f5f5',
                'dark-text-secondary': '#a3a3a3',
                'dark-text-muted': '#737373',
                'dark-sidebar': '#161616',
            },
            boxShadow: {
                'soft': '0 2px 8px rgba(0, 0, 0, 0.08)',
                'soft-lg': '0 4px 16px rgba(0, 0, 0, 0.12)',
                'glow': '0 0 20px rgba(251, 191, 36, 0.15)',
                'glow-lg': '0 0 30px rgba(251, 191, 36, 0.25)',
            },
            backdropBlur: {
                xs: '2px',
            },
            animation: {
                'fade-in': 'fadeIn 0.3s ease-in-out',
                'slide-up': 'slideUp 0.3s ease-out',
                'scale-in': 'scaleIn 0.2s ease-out',
            },
            keyframes: {
                fadeIn: {
                    '0%': { opacity: '0' },
                    '100%': { opacity: '1' },
                },
                slideUp: {
                    '0%': { transform: 'translateY(10px)', opacity: '0' },
                    '100%': { transform: 'translateY(0)', opacity: '1' },
                },
                scaleIn: {
                    '0%': { transform: 'scale(0.95)', opacity: '0' },
                    '100%': { transform: 'scale(1)', opacity: '1' },
                },
            },
        },
    },
    plugins: [],
}
