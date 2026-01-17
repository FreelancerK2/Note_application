import type { Note, CreateNoteDto, UpdateNoteDto, LoginDto, RegisterDto, User, UpdateProfileDto, ChangePasswordDto, Folder, CreateFolderDto, UpdateFolderDto, ForgotPasswordDto } from '@/types'

// Simulate API delay
const delay = (ms: number) => new Promise(resolve => setTimeout(resolve, ms))

// Storage keys
const STORAGE_USERS_KEY = 'mock_users'
const STORAGE_NOTES_KEY = 'mock_notes'
const STORAGE_FOLDERS_KEY = 'mock_folders'

// Helper to get users from localStorage
const getUsers = (): Array<User & { password: string }> => {
    const stored = localStorage.getItem(STORAGE_USERS_KEY)
    if (!stored) {
        // Initialize with test users
        const testUsers = [
            {
                id: '1',
                email: 'test@example.com',
                name: 'Test User',
                password: 'Test123456'
            },
            {
                id: '2',
                email: 'demo@example.com',
                name: 'Demo User',
                password: 'Demo123456'
            }
        ]
        localStorage.setItem(STORAGE_USERS_KEY, JSON.stringify(testUsers))
        return testUsers
    }
    const users = JSON.parse(stored)
    // Ensure test users exist and have correct passwords
    const testUser1Index = users.findIndex((u: any) => u.email.toLowerCase() === 'test@example.com')
    const testUser2Index = users.findIndex((u: any) => u.email.toLowerCase() === 'demo@example.com')

    // Always reset test users to default passwords
    if (testUser1Index !== -1) {
        // Update existing test user
        users[testUser1Index] = {
            id: '1',
            email: 'test@example.com',
            name: 'Test User',
            password: 'Test123456'
        }
    } else {
        // Add test user if missing
        users.push({
            id: '1',
            email: 'test@example.com',
            name: 'Test User',
            password: 'Test123456'
        })
    }

    if (testUser2Index !== -1) {
        // Update existing demo user
        users[testUser2Index] = {
            id: '2',
            email: 'demo@example.com',
            name: 'Demo User',
            password: 'Demo123456'
        }
    } else {
        // Add demo user if missing
        users.push({
            id: '2',
            email: 'demo@example.com',
            name: 'Demo User',
            password: 'Demo123456'
        })
    }

    // Always save to ensure test users have correct passwords
    localStorage.setItem(STORAGE_USERS_KEY, JSON.stringify(users))

    return users
}

// Helper to save users to localStorage
const saveUsers = (users: Array<User & { password: string }>) => {
    localStorage.setItem(STORAGE_USERS_KEY, JSON.stringify(users))
}

// Helper to get notes from localStorage
const getNotes = (): Note[] => {
    const stored = localStorage.getItem(STORAGE_NOTES_KEY)
    if (!stored) return []
    const notes = JSON.parse(stored)
    // Convert date strings back to Date objects
    return notes.map((note: any) => ({
        ...note,
        createdAt: new Date(note.createdAt),
        updatedAt: new Date(note.updatedAt),
        deletedAt: note.deletedAt ? new Date(note.deletedAt) : undefined
    }))
}

// Helper to save notes to localStorage
const saveNotes = (notes: Note[]) => {
    try {
        localStorage.setItem(STORAGE_NOTES_KEY, JSON.stringify(notes))
        console.log(`[MockAPI] Saved ${notes.length} notes to localStorage`)
    } catch (error) {
        console.error('[MockAPI] Error saving notes to localStorage:', error)
        // Check if localStorage is full
        if (error instanceof DOMException && error.name === 'QuotaExceededError') {
            console.error('[MockAPI] localStorage is full! Consider using the real API with database storage.')
        }
        throw error
    }
}

// Helper to get current user ID from token
const getCurrentUserId = (): string | null => {
    const token = localStorage.getItem('token')
    if (!token) {
        console.warn('[MockAPI] No token found in localStorage')
        return null
    }
    try {
        // Simple token decode (assuming token format is user_id:random)
        const parts = token.split(':')
        const userId = parts[0] || null
        if (!userId) {
            console.warn('[MockAPI] Invalid token format, could not extract userId:', token.substring(0, 20) + '...')
        }
        return userId
    } catch (error) {
        console.error('[MockAPI] Error extracting userId from token:', error)
        return null
    }
}

export const mockAuthApi = {
    login: async (credentials: LoginDto): Promise<User> => {
        await delay(500) // Simulate network delay

        const users = getUsers()
        // Normalize email to lowercase for comparison
        const normalizedEmail = credentials.email.toLowerCase().trim()
        const user = users.find(u =>
            u.email.toLowerCase().trim() === normalizedEmail &&
            u.password === credentials.password
        )

        if (!user) {
            // Check if email exists but password is wrong
            const emailExists = users.some(u => u.email.toLowerCase().trim() === normalizedEmail)
            if (emailExists) {
                throw new Error('Invalid password. Please check your password and try again.')
            }
            throw new Error('Invalid email or password. Use test@example.com / Test123456 or register a new account.')
        }

        const { password, ...userWithoutPassword } = user
        const token = `${user.id}:${Date.now()}${Math.random()}`

        return {
            ...userWithoutPassword,
            token
        }
    },

    register: async (data: RegisterDto): Promise<User> => {
        await delay(500) // Simulate network delay

        const users = getUsers()

        // Check if user already exists
        if (users.some(u => u.email === data.email)) {
            throw new Error('User with this email already exists')
        }

        const newUser = {
            id: Date.now().toString(),
            email: data.email,
            name: data.name,
            password: data.password
        }

        users.push(newUser)
        saveUsers(users)

        const { password, ...userWithoutPassword } = newUser
        const token = `${newUser.id}:${Date.now()}${Math.random()}`

        return {
            ...userWithoutPassword,
            token
        }
    },

    logout: async (): Promise<void> => {
        await delay(200)
        // Token removal is handled by the store
    },

    updateProfile: async (data: UpdateProfileDto): Promise<User> => {
        await delay(400)
        const userId = getCurrentUserId()
        if (!userId) throw new Error('Unauthorized')

        const users = getUsers()
        const userIndex = users.findIndex(u => u.id === userId)
        if (userIndex === -1) throw new Error('User not found')

        const updatedUser = {
            ...users[userIndex],
            ...data
        }
        users[userIndex] = updatedUser
        saveUsers(users)

        const { password, ...userWithoutPassword } = updatedUser
        return userWithoutPassword
    },

    changePassword: async (data: ChangePasswordDto): Promise<void> => {
        await delay(400)
        const userId = getCurrentUserId()
        if (!userId) throw new Error('Unauthorized')

        const users = getUsers()
        const user = users.find(u => u.id === userId)
        if (!user) throw new Error('User not found')

        if (user.password !== data.currentPassword) {
            throw new Error('Current password is incorrect')
        }

        user.password = data.newPassword
        saveUsers(users)
    },

    uploadProfileImage: async (file: File): Promise<User> => {
        await delay(500)
        const userId = getCurrentUserId()
        if (!userId) throw new Error('Unauthorized')

        // Validate file type
        if (!file.type.startsWith('image/')) {
            throw new Error('File must be an image')
        }

        // Validate file size (max 5MB)
        if (file.size > 5 * 1024 * 1024) {
            throw new Error('Image size must be less than 5MB')
        }

        // Convert image to data URL for storage
        const reader = new FileReader()
        const dataUrl = await new Promise<string>((resolve, reject) => {
            reader.onload = () => resolve(reader.result as string)
            reader.onerror = reject
            reader.readAsDataURL(file)
        })

        const users = getUsers()
        const userIndex = users.findIndex(u => u.id === userId)
        if (userIndex === -1) throw new Error('User not found')

        const updatedUser = {
            ...users[userIndex],
            profileImageUrl: dataUrl
        }
        users[userIndex] = updatedUser
        saveUsers(users)

        const { password, ...userWithoutPassword } = updatedUser
        return userWithoutPassword
    },

    getCurrentUser: async (): Promise<User> => {
        await delay(200)
        const userId = getCurrentUserId()
        if (!userId) throw new Error('Unauthorized')

        const users = getUsers()
        const user = users.find(u => u.id === userId)
        if (!user) throw new Error('User not found')

        const { password, ...userWithoutPassword } = user
        return userWithoutPassword
    },

    loginWithGoogle: async (accessToken?: string): Promise<User> => {
        await delay(800) // Simulate OAuth redirect delay

        const users = getUsers()

        let googleUserInfo: { email: string; name: string; picture?: string } | null = null

        // If accessToken is provided, fetch real user info from Google
        if (accessToken) {
            try {
                // Fetch user information from Google's userinfo endpoint
                const response = await fetch('https://www.googleapis.com/oauth2/v2/userinfo', {
                    headers: {
                        'Authorization': `Bearer ${accessToken}`
                    }
                })

                if (response.ok) {
                    const data = await response.json()
                    console.log('Google user info fetched:', data)
                    googleUserInfo = {
                        email: data.email || '',
                        name: data.name || data.email?.split('@')[0] || 'Google User',
                        picture: data.picture || undefined
                    }
                    console.log('Processed Google user info:', googleUserInfo)
                } else {
                    const errorText = await response.text()
                    console.error('Failed to fetch Google user info:', response.status, errorText)
                    throw new Error(`Failed to fetch user info from Google: ${response.status}`)
                }
            } catch (error) {
                console.error('Error fetching Google user info:', error)
                // Fallback to mock data if Google API call fails
                googleUserInfo = {
                    email: 'google.user@example.com',
                    name: 'Google User'
                }
            }
        } else {
            // Fallback for mock mode without access token
            googleUserInfo = {
                email: 'google.user@example.com',
                name: 'Google User'
            }
        }

        // Find existing user by email
        let user = users.find(u => u.email.toLowerCase() === googleUserInfo!.email.toLowerCase())

        if (!user) {
            // Create a new user for Google OAuth
            const newUser = {
                id: `google_${Date.now()}`,
                email: googleUserInfo.email,
                name: googleUserInfo.name,
                password: '', // No password for OAuth users
                profileImageUrl: googleUserInfo.picture
            }
            users.push(newUser)
            saveUsers(users)
            user = newUser
        } else {
            // Update existing user with latest Google info (name and profile image might have changed)
            user.name = googleUserInfo.name
            // Always update profile image if available from Google
            if (googleUserInfo.picture) {
                user.profileImageUrl = googleUserInfo.picture
            } else {
                // If no picture from Google, keep existing or clear it
                // Don't clear it if user already has a custom uploaded image
            }
            saveUsers(users)
        }

        const { password, ...userWithoutPassword } = user
        const token = `${user.id}:${Date.now()}${Math.random()}`

        console.log('Returning user data:', { ...userWithoutPassword, token: '***' })

        return {
            ...userWithoutPassword,
            token
        }
    },

    forgotPassword: async (data: ForgotPasswordDto): Promise<void> => {
        await delay(500) // Simulate network delay

        const users = getUsers()
        const normalizedEmail = data.email.toLowerCase().trim()
        const user = users.find(u => u.email.toLowerCase().trim() === normalizedEmail)

        // For security, always return success even if user doesn't exist
        // This prevents email enumeration attacks
        if (user) {
            // In a real app, this would send a password reset email
            // For mock, we'll just log it (in production, send email with reset link)
            console.log(`Password reset email would be sent to: ${user.email}`)
        }

        // Always return success to prevent email enumeration
        return
    }
}

export const mockNotesApi = {
    getAll: async (includeDeleted: boolean = false): Promise<Note[]> => {
        await delay(300)
        const userId = getCurrentUserId()
        if (!userId) {
            console.error('[MockAPI] Cannot get notes: No userId found. Token:', localStorage.getItem('token') ? 'exists' : 'missing')
            throw new Error('Unauthorized')
        }

        const notes = getNotes()
        console.log(`[MockAPI] Retrieved ${notes.length} total notes from localStorage, filtering for userId: ${userId}`)

        // Filter notes by current user and deleted status
        const filtered = notes.filter(note => {
            const noteUserId = (note as any).userId
            const isUserNote = noteUserId === userId
            if (includeDeleted) {
                return isUserNote && note.deleted === true
            }
            return isUserNote && note.deleted !== true
        })

        console.log(`[MockAPI] Found ${filtered.length} notes for current user`)
        return filtered
    },

    getById: async (id: string): Promise<Note> => {
        await delay(200)
        const userId = getCurrentUserId()
        if (!userId) throw new Error('Unauthorized')

        const notes = getNotes()
        const note = notes.find(n => n.id === id && (n as any).userId === userId)

        if (!note) {
            throw new Error('Note not found')
        }

        return note
    },

    create: async (data: CreateNoteDto): Promise<Note> => {
        await delay(400)
        const userId = getCurrentUserId()
        if (!userId) {
            console.error('[MockAPI] Cannot create note: No userId found. Token:', localStorage.getItem('token') ? 'exists' : 'missing')
            throw new Error('Unauthorized')
        }

        const notes = getNotes()
        const now = new Date()

        const newNote: Note = {
            id: Date.now().toString(),
            title: data.title,
            description: data.description || '',
            content: data.content || '',
            createdAt: now,
            updatedAt: now,
            folderId: data.folderId
        }

            // Store userId with note
            ; (newNote as any).userId = userId

        notes.push(newNote)
        saveNotes(notes)

        console.log(`[MockAPI] Created note with ID: ${newNote.id}, userId: ${userId}. Total notes in storage: ${notes.length}`)

        // Verify note was saved
        const savedNotes = getNotes()
        const savedNote = savedNotes.find(n => n.id === newNote.id)
        if (!savedNote) {
            console.error('[MockAPI] ERROR: Note was not saved to localStorage!')
        } else {
            console.log('[MockAPI] Note successfully saved and verified in localStorage')
        }

        return newNote
    },

    update: async (id: string, data: UpdateNoteDto): Promise<Note> => {
        await delay(400)
        const userId = getCurrentUserId()
        if (!userId) throw new Error('Unauthorized')

        const notes = getNotes()
        const noteIndex = notes.findIndex(n => n.id === id && (n as any).userId === userId)

        if (noteIndex === -1) {
            throw new Error('Note not found')
        }

        const updatedNote: Note = {
            ...notes[noteIndex],
            ...data,
            updatedAt: new Date()
        }

        notes[noteIndex] = updatedNote
        saveNotes(notes)

        return updatedNote
    },

    delete: async (id: string): Promise<void> => {
        await delay(300)
        const userId = getCurrentUserId()
        if (!userId) throw new Error('Unauthorized')

        const notes = getNotes()
        const noteIndex = notes.findIndex(n => n.id === id && (n as any).userId === userId)

        if (noteIndex === -1) {
            throw new Error('Note not found')
        }

        // Soft delete: mark as deleted instead of removing
        notes[noteIndex] = {
            ...notes[noteIndex],
            deleted: true,
            deletedAt: new Date()
        }

        saveNotes(notes)
    },

    restore: async (id: string): Promise<Note> => {
        await delay(300)
        const userId = getCurrentUserId()
        if (!userId) throw new Error('Unauthorized')

        const notes = getNotes()
        const noteIndex = notes.findIndex(n => n.id === id && (n as any).userId === userId)

        if (noteIndex === -1) {
            throw new Error('Note not found')
        }

        // Restore note: remove deleted flag
        const restoredNote: Note = {
            ...notes[noteIndex],
            deleted: false,
            deletedAt: undefined,
            updatedAt: new Date()
        }

        notes[noteIndex] = restoredNote
        saveNotes(notes)

        return restoredNote
    },

    permanentDelete: async (id: string): Promise<void> => {
        await delay(300)
        const userId = getCurrentUserId()
        if (!userId) throw new Error('Unauthorized')

        const notes = getNotes()
        const filteredNotes = notes.filter(n => !(n.id === id && (n as any).userId === userId))

        if (filteredNotes.length === notes.length) {
            throw new Error('Note not found')
        }

        saveNotes(filteredNotes)
    }
}

// Helper to get folders from localStorage
const getFolders = (): Folder[] => {
    const stored = localStorage.getItem(STORAGE_FOLDERS_KEY)
    if (!stored) return []
    const folders = JSON.parse(stored)
    // Convert date strings back to Date objects
    return folders.map((folder: any) => ({
        ...folder,
        createdAt: new Date(folder.createdAt),
        updatedAt: new Date(folder.updatedAt)
    }))
}

// Helper to save folders to localStorage
const saveFolders = (folders: Folder[]) => {
    localStorage.setItem(STORAGE_FOLDERS_KEY, JSON.stringify(folders))
}

// Folder API
export const mockFoldersApi = {
    getAll: async (): Promise<Folder[]> => {
        await delay(300)
        const userId = getCurrentUserId()
        if (!userId) throw new Error('Unauthorized')

        const folders = getFolders()
        return folders.filter((f: any) => f.userId === userId)
    },

    getById: async (id: string): Promise<Folder> => {
        await delay(200)
        const userId = getCurrentUserId()
        if (!userId) throw new Error('Unauthorized')

        const folders = getFolders()
        const folder = folders.find((f: any) => f.id === id && f.userId === userId)

        if (!folder) {
            throw new Error('Folder not found')
        }

        return folder
    },

    create: async (data: CreateFolderDto): Promise<Folder> => {
        await delay(400)
        const userId = getCurrentUserId()
        if (!userId) throw new Error('Unauthorized')

        const folders = getFolders()
        const newFolder: Folder & { userId: string } = {
            id: Date.now().toString() + Math.random().toString(36).substr(2, 9),
            name: data.name,
            createdAt: new Date(),
            updatedAt: new Date(),
            userId
        }

        folders.push(newFolder)
        saveFolders(folders)
        return newFolder
    },

    update: async (id: string, data: UpdateFolderDto): Promise<Folder> => {
        await delay(400)
        const userId = getCurrentUserId()
        if (!userId) throw new Error('Unauthorized')

        const folders = getFolders()
        const index = folders.findIndex((f: any) => f.id === id && f.userId === userId)

        if (index === -1) {
            throw new Error('Folder not found')
        }

        const updatedFolder = {
            ...folders[index],
            ...data,
            updatedAt: new Date()
        }

        folders[index] = updatedFolder
        saveFolders(folders)
        return updatedFolder
    },

    delete: async (id: string): Promise<void> => {
        await delay(300)
        const userId = getCurrentUserId()
        if (!userId) throw new Error('Unauthorized')

        const folders = getFolders()
        const filteredFolders = folders.filter((f: any) => !(f.id === id && f.userId === userId))

        if (filteredFolders.length === folders.length) {
            throw new Error('Folder not found')
        }

        saveFolders(filteredFolders)

        // Also remove folderId from all notes in this folder
        const notes = getNotes()
        const updatedNotes = notes.map((note: any) => {
            if (note.folderId === id && note.userId === userId) {
                return { ...note, folderId: undefined }
            }
            return note
        })
        saveNotes(updatedNotes)
    }
}

