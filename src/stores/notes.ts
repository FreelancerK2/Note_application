import { defineStore } from 'pinia'
import { ref, computed, nextTick } from 'vue'
import type { Note, CreateNoteDto, UpdateNoteDto, NotesFilter } from '@/types'
import { notesApi } from '@/services/api'

export const useNotesStore = defineStore('notes', () => {
  const notes = ref<Note[]>([])
  const deletedNotes = ref<Note[]>([])
  const currentNote = ref<Note | null>(null)
  const isLoading = ref(false)
  const error = ref<string | null>(null)

  const filter = ref<NotesFilter>({
    searchQuery: '',
    sortField: 'createdAt',
    sortOrder: 'desc'
  })

  const filteredAndSortedNotes = computed(() => {
    let result = [...notes.value]

    if (filter.value.searchQuery) {
      const query = filter.value.searchQuery.toLowerCase()
      result = result.filter(note =>
        note.title.toLowerCase().includes(query) ||
        note.content.toLowerCase().includes(query)
      )
    }

    result.sort((a, b) => {
      const field = filter.value.sortField
      let aValue: any = a[field]
      let bValue: any = b[field]

      if (field === 'createdAt' || field === 'updatedAt') {
        aValue = new Date(aValue).getTime()
        bValue = new Date(bValue).getTime()
      } else {
        aValue = aValue.toLowerCase()
        bValue = bValue.toLowerCase()
      }

      if (filter.value.sortOrder === 'asc') {
        return aValue > bValue ? 1 : -1
      } else {
        return aValue < bValue ? 1 : -1
      }
    })

    return result
  })

  const fetchNotes = async (includeDeleted: boolean = false) => {
    try {
      isLoading.value = true
      error.value = null
      if (includeDeleted) {
        deletedNotes.value = await notesApi.getAll(true)
      } else {
        notes.value = await notesApi.getAll(false)
      }
    } catch (err: any) {
      const errorMessage = err.response?.data?.message || err.message || 'Failed to fetch notes'
      error.value = errorMessage
      console.error('Error fetching notes:', err)

      // If unauthorized, log additional info for debugging
      if (errorMessage.includes('Unauthorized') || err.response?.status === 401) {
        console.error('Authentication issue detected. Token:', localStorage.getItem('token') ? 'exists' : 'missing')
      }
    } finally {
      isLoading.value = false
    }
  }

  const fetchNoteById = async (id: string) => {
    try {
      isLoading.value = true
      error.value = null
      currentNote.value = await notesApi.getById(id)
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to fetch note'
    } finally {
      isLoading.value = false
    }
  }

  const createNote = async (data: CreateNoteDto) => {
    try {
      isLoading.value = true
      error.value = null
      const createdNote = await notesApi.create(data)

      // Verify note was actually created
      if (!createdNote || !createdNote.id) {
        throw new Error('Note creation failed: No note ID returned')
      }

      // Create a completely new note object with proper Date objects
      // This ensures Vue reactivity detects all changes including nested properties
      const newNote: Note = {
        ...createdNote,
        // Ensure dates are proper Date objects
        createdAt: createdNote.createdAt instanceof Date
          ? createdNote.createdAt
          : new Date(createdNote.createdAt),
        updatedAt: createdNote.updatedAt instanceof Date
          ? createdNote.updatedAt
          : new Date(createdNote.updatedAt),
        deletedAt: createdNote.deletedAt
          ? (createdNote.deletedAt instanceof Date
            ? createdNote.deletedAt
            : new Date(createdNote.deletedAt))
          : undefined
      }

      // Replace the entire array with a completely new array reference
      // This ensures Vue reactivity properly detects the change
      notes.value = [newNote, ...notes.value.map(note => ({ ...note }))]

      // Force Vue to recognize the change by waiting for next tick
      await nextTick()

      return newNote
    } catch (err: any) {
      const errorMessage = err.response?.data?.message || err.message || 'Failed to create note'
      error.value = errorMessage
      console.error('Error creating note:', err)

      // If unauthorized, log additional info for debugging
      if (errorMessage.includes('Unauthorized') || err.response?.status === 401) {
        console.error('Authentication issue detected. Token:', localStorage.getItem('token') ? 'exists' : 'missing')
      }
      return null
    } finally {
      isLoading.value = false
    }
  }

  const updateNote = async (id: string, data: UpdateNoteDto) => {
    try {
      isLoading.value = true
      error.value = null
      const updatedNote = await notesApi.update(id, data)
      const index = notes.value.findIndex(note => note.id === id)
      if (index !== -1) {
        // Create a completely new note object with all properties spread
        // This ensures Vue reactivity detects all changes including nested properties
        const newNote: Note = {
          ...updatedNote,
          // Ensure dates are proper Date objects
          createdAt: updatedNote.createdAt instanceof Date
            ? updatedNote.createdAt
            : new Date(updatedNote.createdAt),
          updatedAt: updatedNote.updatedAt instanceof Date
            ? updatedNote.updatedAt
            : new Date(updatedNote.updatedAt),
          deletedAt: updatedNote.deletedAt
            ? (updatedNote.deletedAt instanceof Date
              ? updatedNote.deletedAt
              : new Date(updatedNote.deletedAt))
            : undefined
        }

        // Replace the entire array with a completely new array reference
        // Create a new array that doesn't share any references with the old one
        const newArray: Note[] = []
        for (let i = 0; i < notes.value.length; i++) {
          if (i === index) {
            newArray.push(newNote)
          } else {
            // Create new object references for all other notes too
            newArray.push({ ...notes.value[i] })
          }
        }
        notes.value = newArray

        // Force Vue to recognize the change by waiting for next tick
        await nextTick()

        // Log for debugging
        console.log('[NotesStore] Note updated:', {
          id: newNote.id,
          title: newNote.title.substring(0, 30),
          updatedAt: newNote.updatedAt,
          arrayLength: notes.value.length
        })
      }
      // Also update currentNote if it's the same note
      if (currentNote.value?.id === id) {
        currentNote.value = {
          ...updatedNote,
          createdAt: updatedNote.createdAt instanceof Date
            ? updatedNote.createdAt
            : new Date(updatedNote.createdAt),
          updatedAt: updatedNote.updatedAt instanceof Date
            ? updatedNote.updatedAt
            : new Date(updatedNote.updatedAt),
          deletedAt: updatedNote.deletedAt
            ? (updatedNote.deletedAt instanceof Date
              ? updatedNote.deletedAt
              : new Date(updatedNote.deletedAt))
            : undefined
        }
      }
      return updatedNote
    } catch (err: any) {
      error.value = err.response?.data?.message || 'Failed to update note'
      return null
    } finally {
      isLoading.value = false
    }
  }

  const deleteNote = async (id: string) => {
    try {
      isLoading.value = true
      error.value = null
      await notesApi.delete(id)
      // Remove from active notes (soft delete)
      notes.value = notes.value.filter(note => note.id !== id)
      if (currentNote.value?.id === id) {
        currentNote.value = null
      }
      // Refresh deleted notes list
      await fetchNotes(true)
      return true
    } catch (err: any) {
      error.value = err.response?.data?.message || err.message || 'Failed to delete note'
      return false
    } finally {
      isLoading.value = false
    }
  }

  const restoreNote = async (id: string) => {
    try {
      isLoading.value = true
      error.value = null
      const restoredNote = await notesApi.restore(id)
      // Remove from deleted notes
      deletedNotes.value = deletedNotes.value.filter(note => note.id !== id)
      // Add back to active notes
      notes.value.unshift(restoredNote)
      return true
    } catch (err: any) {
      error.value = err.response?.data?.message || err.message || 'Failed to restore note'
      return false
    } finally {
      isLoading.value = false
    }
  }

  const permanentDeleteNote = async (id: string) => {
    try {
      isLoading.value = true
      error.value = null
      await notesApi.permanentDelete(id)
      deletedNotes.value = deletedNotes.value.filter(note => note.id !== id)
      return true
    } catch (err: any) {
      error.value = err.response?.data?.message || err.message || 'Failed to permanently delete note'
      return false
    } finally {
      isLoading.value = false
    }
  }

  const setFilter = (newFilter: Partial<NotesFilter>) => {
    filter.value = { ...filter.value, ...newFilter }
  }

  const clearError = () => {
    error.value = null
  }

  const deletedNotesCount = computed(() => deletedNotes.value.length)

  return {
    notes,
    deletedNotes,
    currentNote,
    isLoading,
    error,
    filter,
    filteredAndSortedNotes,
    deletedNotesCount,
    fetchNotes,
    fetchNoteById,
    createNote,
    updateNote,
    deleteNote,
    restoreNote,
    permanentDeleteNote,
    setFilter,
    clearError
  }
})
