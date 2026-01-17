import axios from 'axios'
import type { Note, CreateNoteDto, UpdateNoteDto, LoginDto, RegisterDto, User, UpdateProfileDto, ChangePasswordDto, Folder, CreateFolderDto, UpdateFolderDto, ForgotPasswordDto } from '@/types'
import { mockAuthApi, mockNotesApi, mockFoldersApi } from './mockApi'

// Check if we should use mock API (test mode)
// Default to mock API unless explicitly configured to use real API
const envApiUrl = import.meta.env.VITE_API_BASE_URL
const hasApiBaseUrl = envApiUrl && typeof envApiUrl === 'string' && envApiUrl.trim() !== ''
const useMockExplicitly = import.meta.env.VITE_USE_MOCK_API === 'true'
const disableMock = import.meta.env.VITE_USE_MOCK_API === 'false'

// Use mock API by default, unless explicitly disabled or real API URL is provided
const USE_MOCK_API = disableMock ? false : (useMockExplicitly || !hasApiBaseUrl)

// Log which API mode is being used (for debugging)
if (USE_MOCK_API) {
  console.log('🔧 Using Mock API (no backend required)')
  console.log('   Data is stored in browser localStorage')
  console.log('   To use real API, set VITE_API_BASE_URL in .env file')
} else {
  console.log('🌐 Using Real API:', envApiUrl)
  console.log('   Data is stored in SQL Server database')
}

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:3000/api'

const api = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json'
  }
})

api.interceptors.request.use((config) => {
  const token = localStorage.getItem('token')
  if (token) {
    config.headers.Authorization = `Bearer ${token}`
  }
  // Remove Content-Type header for FormData requests (browser will set it with boundary)
  if (config.data instanceof FormData) {
    // Use delete and also explicitly set to undefined
    if ('Content-Type' in config.headers) {
      delete (config.headers as any)['Content-Type']
    }
  }
  return config
})

// Add response interceptor to handle errors better
api.interceptors.response.use(
  (response) => response,
  (error) => {
    if (error.code === 'ECONNREFUSED' || error.message === 'Network Error') {
      error.message = 'Cannot connect to backend server. Please make sure the backend is running on http://localhost:5000'
    }
    return Promise.reject(error)
  }
)

// Use mock API if in test mode, otherwise use real API
export const authApi = USE_MOCK_API ? mockAuthApi : {
  login: async (credentials: LoginDto): Promise<User> => {
    const response = await api.post<User>('/auth/login', credentials)
    return response.data
  },

  register: async (data: RegisterDto): Promise<User> => {
    const response = await api.post<User>('/auth/register', data)
    return response.data
  },

  logout: async (): Promise<void> => {
    await api.post('/auth/logout')
  },

  updateProfile: async (data: UpdateProfileDto): Promise<User> => {
    const response = await api.put<User>('/auth/profile', data)
    return response.data
  },

  changePassword: async (data: ChangePasswordDto): Promise<void> => {
    await api.post('/auth/change-password', data)
  },

  uploadProfileImage: async (file: File): Promise<User> => {
    const formData = new FormData()
    formData.append('image', file)
    // Axios interceptor will handle removing Content-Type for FormData
    const response = await api.post<User>('/auth/profile/image', formData)
    return response.data
  },

  getCurrentUser: async (): Promise<User> => {
    const response = await api.get<User>('/auth/me')
    return response.data
  },

  loginWithGoogle: async (accessToken?: string): Promise<User> => {
    // Send the Google OAuth access token to the backend for verification
    // AccessToken is required for real API, optional for mock
    if (!accessToken) {
      throw new Error('Google OAuth access token is required')
    }
    const response = await api.post<User>('/auth/google', { accessToken })
    return response.data
  },

  forgotPassword: async (data: ForgotPasswordDto): Promise<void> => {
    await api.post('/auth/forgot-password', data)
  }
}

export const notesApi = USE_MOCK_API ? mockNotesApi : {
  getAll: async (includeDeleted: boolean = false): Promise<Note[]> => {
    const response = await api.get<Note[]>(includeDeleted ? '/notes/deleted' : '/notes')
    return response.data.map(note => ({
      ...note,
      createdAt: new Date(note.createdAt),
      updatedAt: new Date(note.updatedAt),
      deletedAt: note.deletedAt ? new Date(note.deletedAt) : undefined
    }))
  },

  getById: async (id: string): Promise<Note> => {
    const response = await api.get<Note>(`/notes/${id}`)
    return {
      ...response.data,
      createdAt: new Date(response.data.createdAt),
      updatedAt: new Date(response.data.updatedAt)
    }
  },

  create: async (data: CreateNoteDto): Promise<Note> => {
    const response = await api.post<Note>('/notes', data)
    return {
      ...response.data,
      createdAt: new Date(response.data.createdAt),
      updatedAt: new Date(response.data.updatedAt)
    }
  },

  update: async (id: string, data: UpdateNoteDto): Promise<Note> => {
    const response = await api.put<Note>(`/notes/${id}`, data)
    return {
      ...response.data,
      createdAt: new Date(response.data.createdAt),
      updatedAt: new Date(response.data.updatedAt)
    }
  },

  delete: async (id: string): Promise<void> => {
    await api.delete(`/notes/${id}`)
  },

  restore: async (id: string): Promise<Note> => {
    if (USE_MOCK_API) {
      return mockNotesApi.restore(id)
    }
    const response = await api.post<Note>(`/notes/${id}/restore`)
    return {
      ...response.data,
      createdAt: new Date(response.data.createdAt),
      updatedAt: new Date(response.data.updatedAt)
    }
  },

  permanentDelete: async (id: string): Promise<void> => {
    if (USE_MOCK_API) {
      await mockNotesApi.permanentDelete(id)
      return
    }
    await api.delete(`/notes/${id}/permanent`)
  }
}

export const foldersApi = USE_MOCK_API ? mockFoldersApi : {
  getAll: async (): Promise<Folder[]> => {
    const response = await api.get<Folder[]>('/folders')
    return response.data.map(folder => ({
      ...folder,
      createdAt: new Date(folder.createdAt),
      updatedAt: new Date(folder.updatedAt)
    }))
  },

  getById: async (id: string): Promise<Folder> => {
    const response = await api.get<Folder>(`/folders/${id}`)
    return {
      ...response.data,
      createdAt: new Date(response.data.createdAt),
      updatedAt: new Date(response.data.updatedAt)
    }
  },

  create: async (data: CreateFolderDto): Promise<Folder> => {
    const response = await api.post<Folder>('/folders', data)
    return {
      ...response.data,
      createdAt: new Date(response.data.createdAt),
      updatedAt: new Date(response.data.updatedAt)
    }
  },

  update: async (id: string, data: UpdateFolderDto): Promise<Folder> => {
    const response = await api.put<Folder>(`/folders/${id}`, data)
    return {
      ...response.data,
      createdAt: new Date(response.data.createdAt),
      updatedAt: new Date(response.data.updatedAt)
    }
  },

  delete: async (id: string): Promise<void> => {
    await api.delete(`/folders/${id}`)
  }
}

export default api
