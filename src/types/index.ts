export interface Note {
    id: string
    title: string
    description?: string
    content: string
    createdAt: Date
    updatedAt: Date
    deleted?: boolean
    deletedAt?: Date
    folderId?: string
}

export interface CreateNoteDto {
    title: string
    description?: string
    content?: string
    folderId?: string
}

export interface UpdateNoteDto {
    title?: string
    description?: string
    content?: string
}

export interface User {
    id: string
    email: string
    name: string
    profileImageUrl?: string
    token?: string
}

export interface UpdateProfileDto {
    name?: string
    email?: string
}

export interface ChangePasswordDto {
    currentPassword: string
    newPassword: string
}

export interface LoginDto {
    email: string
    password: string
}

export interface RegisterDto {
    name: string
    email: string
    password: string
}

export interface ForgotPasswordDto {
    email: string
}

export type SortField = 'createdAt' | 'updatedAt' | 'title'
export type SortOrder = 'asc' | 'desc'

export interface NotesFilter {
    searchQuery: string
    sortField: SortField
    sortOrder: SortOrder
}

export interface Folder {
    id: string
    name: string
    createdAt: Date
    updatedAt: Date
}

export interface CreateFolderDto {
    name: string
}

export interface UpdateFolderDto {
    name?: string
}
