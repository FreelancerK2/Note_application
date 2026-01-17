import { defineStore } from 'pinia'
import { ref } from 'vue'
import type { Folder, CreateFolderDto, UpdateFolderDto } from '@/types'
import { foldersApi } from '@/services/api'

export const useFoldersStore = defineStore('folders', () => {
    const folders = ref<Folder[]>([])
    const currentFolder = ref<Folder | null>(null)
    const isLoading = ref(false)
    const error = ref<string | null>(null)

    const fetchFolders = async () => {
        try {
            isLoading.value = true
            error.value = null
            folders.value = await foldersApi.getAll()
        } catch (err: any) {
            error.value = err.response?.data?.message || err.message || 'Failed to fetch folders'
        } finally {
            isLoading.value = false
        }
    }

    const fetchFolderById = async (id: string) => {
        try {
            isLoading.value = true
            error.value = null
            currentFolder.value = await foldersApi.getById(id)
        } catch (err: any) {
            error.value = err.response?.data?.message || 'Failed to fetch folder'
        } finally {
            isLoading.value = false
        }
    }

    const createFolder = async (data: CreateFolderDto) => {
        try {
            isLoading.value = true
            error.value = null
            const newFolder = await foldersApi.create(data)
            folders.value.push(newFolder)
            return newFolder
        } catch (err: any) {
            error.value = err.response?.data?.message || 'Failed to create folder'
            return null
        } finally {
            isLoading.value = false
        }
    }

    const updateFolder = async (id: string, data: UpdateFolderDto) => {
        try {
            isLoading.value = true
            error.value = null
            const updatedFolder = await foldersApi.update(id, data)
            const index = folders.value.findIndex(folder => folder.id === id)
            if (index !== -1) {
                folders.value[index] = updatedFolder
            }
            if (currentFolder.value?.id === id) {
                currentFolder.value = updatedFolder
            }
            return updatedFolder
        } catch (err: any) {
            error.value = err.response?.data?.message || 'Failed to update folder'
            return null
        } finally {
            isLoading.value = false
        }
    }

    const deleteFolder = async (id: string) => {
        try {
            isLoading.value = true
            error.value = null
            await foldersApi.delete(id)
            folders.value = folders.value.filter(folder => folder.id !== id)
            if (currentFolder.value?.id === id) {
                currentFolder.value = null
            }
            return true
        } catch (err: any) {
            error.value = err.response?.data?.message || err.message || 'Failed to delete folder'
            return false
        } finally {
            isLoading.value = false
        }
    }

    const clearError = () => {
        error.value = null
    }

    return {
        folders,
        currentFolder,
        isLoading,
        error,
        fetchFolders,
        fetchFolderById,
        createFolder,
        updateFolder,
        deleteFolder,
        clearError
    }
})

