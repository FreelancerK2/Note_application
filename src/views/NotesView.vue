<template>
  <div class="min-h-screen bg-gray-50 dark:bg-dark-bg flex relative">

    <!-- Mobile Backdrop -->
    <div
      v-if="sidebarVisible"
      @click="toggleSidebar"
      class="lg:hidden fixed inset-0 bg-black/50 z-40 transition-opacity duration-300"
    ></div>

    <!-- Sidebar Navigation - Modern Design -->
    <aside 
      v-if="sidebarVisible" 
      class="flex flex-col w-72 bg-white dark:bg-dark-sidebar border-r border-gray-200 dark:border-dark-border h-screen overflow-hidden z-50 transition-transform duration-300 lg:transition-none"
      :class="[
        'fixed lg:sticky lg:top-0',
        'lg:rounded-r-3xl lg:mr-4'
      ]"
    >
      <!-- Top Actions Bar -->
      <div class="p-4 flex items-center justify-end gap-1">
        <!-- New Folder Button -->
        <button
          @click="handleNewFolder"
          class="p-3 bg-white dark:bg-dark-sidebar rounded-xl text-gray-500 dark:text-dark-text-secondary hover:text-gray-700 dark:hover:text-dark-text hover:bg-gray-100 dark:hover:bg-dark-hover shadow-lg transition-all duration-200"
          title="New Folder"
        >
          <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 7v10a2 2 0 002 2h14a2 2 0 002-2V9a2 2 0 00-2-2h-6l-2-2H5a2 2 0 00-2 2z" />
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 11v6m0 0l-3-3m3 3l3-3" />
          </svg>
        </button>
        <!-- Hide Sidebar Button -->
        <button
          @click="toggleSidebar"
          class="p-3 bg-white dark:bg-dark-sidebar rounded-xl text-gray-500 dark:text-dark-text-secondary hover:text-gray-700 dark:hover:text-dark-text hover:bg-gray-100 dark:hover:bg-dark-hover shadow-lg transition-all duration-200"
          title="Hide sidebar"
        >
          <svg class="w-6 h-6" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
          </svg>
        </button>
      </div>

      <!-- Navigation Items -->
      <div class="flex-1 p-4 space-y-2 overflow-y-auto">

        <!-- All Notes -->
        <button
          @click="selectedFolderId = null; currentView = 'all'; closeSidebarOnMobile()"
          :class="[
            'w-full group flex items-center justify-between gap-3 px-4 py-2.5 rounded-xl text-left transition-all duration-300',
            currentView === 'all'
              ? 'bg-gradient-to-r from-yellow-100 to-amber-100 dark:from-yellow-900/30 dark:to-amber-900/30 text-yellow-900 dark:text-yellow-500 shadow-soft'
              : 'text-gray-700 dark:text-dark-text-secondary hover:bg-gray-100/80 dark:hover:bg-dark-hover/80 hover:shadow-soft'
          ]"
        >
          <div class="flex items-center gap-3">
          <svg class="w-5 h-5 transition-transform duration-300 group-hover:scale-110" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
          </svg>
            <span class="text-sm font-medium">Notes</span>
          </div>
          <span class="text-xs font-semibold px-2 py-0.5 rounded-full bg-gray-200 dark:bg-dark-card-hover">{{ notesStore.notes.length }}</span>
        </button>

        <!-- Folders Section -->
        <div v-if="foldersStore.folders.length > 0" class="mt-4">
          <div class="px-4 py-2 text-xs font-semibold text-gray-500 dark:text-dark-text-secondary uppercase tracking-wider">
            Folders
          </div>
          <div class="space-y-1">
            <div
              v-for="folder in foldersStore.folders"
              :key="folder.id"
              class="relative"
              @contextmenu.prevent="showFolderContextMenu($event, folder.id)"
            >
        <button
                @click="selectFolder(folder.id)"
          :class="[
            'w-full group flex items-center justify-between gap-3 px-4 py-2.5 rounded-xl text-left transition-all duration-300',
                  selectedFolderId === folder.id
              ? 'bg-gradient-to-r from-yellow-100 to-amber-100 dark:from-yellow-900/30 dark:to-amber-900/30 text-yellow-900 dark:text-yellow-500 shadow-soft'
              : 'text-gray-700 dark:text-dark-text-secondary hover:bg-gray-100/80 dark:hover:bg-dark-hover/80 hover:shadow-soft'
          ]"
        >
          <div class="flex items-center gap-3">
            <svg class="w-5 h-5 transition-transform duration-300 group-hover:scale-110" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 7v10a2 2 0 002 2h14a2 2 0 002-2V9a2 2 0 00-2-2h-6l-2-2H5a2 2 0 00-2 2z" />
            </svg>
                <span class="text-sm font-medium">{{ folder.name }}</span>
          </div>
              <span class="text-xs font-semibold px-2 py-0.5 rounded-full bg-gray-200 dark:bg-dark-card-hover">
                {{ getNotesInFolder(folder.id).length }}
              </span>
        </button>
            </div>
          </div>
        </div>

        <!-- Recently Deleted -->
        <button
          @click="selectedFolderId = null; currentView = 'deleted'; closeSidebarOnMobile()"
          :class="[
            'w-full group flex items-center justify-between gap-3 px-4 py-2.5 rounded-xl text-left transition-all duration-300',
            currentView === 'deleted'
              ? 'bg-gradient-to-r from-yellow-100 to-amber-100 dark:from-yellow-900/30 dark:to-amber-900/30 text-yellow-900 dark:text-yellow-500 shadow-soft'
              : 'text-gray-700 dark:text-dark-text-secondary hover:bg-gray-100/80 dark:hover:bg-dark-hover/80 hover:shadow-soft'
          ]"
        >
          <div class="flex items-center gap-3">
            <svg class="w-5 h-5 transition-transform duration-300 group-hover:scale-110" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
            </svg>
            <span class="text-sm font-medium">Recently Deleted</span>
          </div>
          <span class="text-xs font-semibold px-2 py-0.5 rounded-full bg-gray-200 dark:bg-dark-card-hover">{{ notesStore.deletedNotesCount }}</span>
        </button>
      </div>

      <!-- User Account Section -->
      <div class="p-4 border-t border-gray-200 dark:border-dark-border">
        <button
          @click.stop="openUserModal"
          type="button"
          class="w-full flex items-center gap-3 p-3 rounded-xl bg-gray-50 dark:bg-dark-card hover:bg-gray-100 dark:hover:bg-dark-hover transition-all duration-300 cursor-pointer"
        >
          <!-- User Avatar -->
          <div class="w-12 h-12 rounded-full flex items-center justify-center text-white font-bold text-base shadow-glow ring-2 ring-yellow-400/20 overflow-hidden bg-gradient-to-br from-yellow-400 via-yellow-500 to-amber-600">
            <img
              v-if="authStore.user?.profileImageUrl"
              :src="authStore.user.profileImageUrl"
              :alt="authStore.user?.name || 'User'"
              class="w-full h-full object-cover"
              @error="handleImageError"
              crossorigin="anonymous"
            />
            <span v-else>{{ getUserInitials() }}</span>
          </div>
          <!-- User Info -->
          <div class="flex-1 min-w-0 text-left">
            <p class="text-sm font-semibold text-gray-900 dark:text-dark-text truncate">
              {{ authStore.user?.name || 'User' }}
            </p>
            <p class="text-xs text-gray-500 dark:text-dark-text-muted truncate mt-0.5">
              {{ authStore.user?.email || '' }}
            </p>
          </div>
        </button>
      </div>
    </aside>

    <!-- Main Content Area -->
    <main class="flex-1 overflow-y-auto bg-gray-50 dark:bg-dark-bg" style="position: relative;">
      <div class="px-4 sm:px-6 lg:px-8 py-6">
        <!-- Error Display -->
        <div v-if="notesStore.error" class="mb-6 bg-red-50 dark:bg-red-900/20 border border-red-200 dark:border-red-800 text-red-700 dark:text-red-400 px-4 py-3 rounded-lg relative" role="alert">
          <span class="block sm:inline text-sm">{{ notesStore.error }}</span>
          <button @click="notesStore.clearError" class="absolute top-0 right-0 px-4 py-3 hover:text-red-900 dark:hover:text-red-300">
            <span class="text-xl">&times;</span>
          </button>
        </div>

        <!-- Search Bar, Sort Controls, and New Note Button - Modern Design -->
        <div v-if="currentView !== 'deleted'" class="mb-8">
          <div class="flex flex-col sm:flex-row gap-3 items-stretch sm:items-center">
            <!-- Forward Button and Search Bar Container -->
            <div class="flex items-center gap-2 w-full sm:w-auto">
              <!-- Flexible Navigation Button (Forward/Backward) - Hidden when sidebar is visible -->
              <button
                v-if="!sidebarVisible"
                @click="handleNavigation"
                class="flex items-center justify-center p-2.5 border border-gray-200 dark:border-dark-border rounded-xl bg-white dark:bg-dark-card text-gray-500 dark:text-dark-text-secondary hover:text-gray-700 dark:hover:text-dark-text hover:bg-gray-100 dark:hover:bg-dark-hover transition-all duration-200 flex-shrink-0"
                :title="navigationDirection === 'back' ? 'Go back' : 'Go forward'"
              >
                <svg v-if="navigationDirection === 'back'" class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 19l-7-7 7-7" />
                </svg>
                <svg v-else class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5l7 7-7 7" />
                </svg>
              </button>
              <!-- Search Bar -->
              <div class="relative group flex-1 sm:max-w-md">
            <input
              id="search"
              v-model="searchQuery"
              type="text"
              placeholder="Search notes..."
                class="w-full pl-12 pr-4 py-3.5 border border-gray-200 dark:border-dark-border rounded-xl bg-white dark:bg-dark-card text-gray-900 dark:text-dark-text placeholder-gray-400 dark:placeholder-dark-text-muted focus:ring-2 focus:ring-yellow-500 dark:focus:ring-yellow-600 focus:border-yellow-500 dark:focus:border-yellow-600 transition-all duration-300 shadow-sm focus:shadow-md font-medium"
            />
            <svg class="absolute left-4 top-4 w-5 h-5 text-gray-400 dark:text-dark-text-muted group-focus-within:text-yellow-500 dark:group-focus-within:text-yellow-600 transition-colors duration-300" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 21l-6-6m2-5a7 7 0 11-14 0 7 7 0 0114 0z" />
            </svg>
              </div>
            </div>

            <!-- Sort Controls -->
            <div class="flex items-center gap-2 px-4 py-2.5 border border-gray-200 dark:border-dark-border rounded-xl bg-white dark:bg-dark-card shadow-sm">
              <!-- Sort Icon -->
              <button
                @click="toggleSortField"
                class="flex items-center justify-center w-5 h-5 text-gray-500 dark:text-dark-text-secondary hover:text-gray-700 dark:hover:text-dark-text transition-colors duration-200"
                title="Change sort field"
              >
                <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 4h13M3 8h9m-9 4h6m4 0l4-4m0 0l4 4m-4-4v12" />
                </svg>
              </button>

              <!-- Sort Field Text -->
              <span class="text-sm font-medium text-gray-700 dark:text-dark-text whitespace-nowrap">
                {{ getSortFieldLabel() }}
              </span>

              <!-- Vertical Separator -->
              <div class="w-px h-5 bg-gray-300 dark:bg-dark-border mx-1"></div>

              <!-- Sort Order Arrow -->
            <button
              @click="sortOrder = sortOrder === 'desc' ? 'asc' : 'desc'"
                class="flex items-center justify-center w-5 h-5 text-gray-500 dark:text-dark-text-secondary hover:text-gray-700 dark:hover:text-dark-text transition-colors duration-200"
              :title="sortOrder === 'desc' ? 'Descending' : 'Ascending'"
            >
                <svg v-if="sortOrder === 'desc'" class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 9l-7 7-7-7" />
              </svg>
                <svg v-else class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 15l7-7 7 7" />
              </svg>
            </button>
          </div>

            <!-- New Note Button -->
            <button
              @click="openCreateModal"
              class="group flex items-center justify-center gap-2 px-5 py-3.5 rounded-xl transition-all duration-300 bg-gradient-to-r from-yellow-500 to-amber-500 hover:from-yellow-600 hover:to-amber-600 text-white font-semibold shadow-glow hover:shadow-glow-lg hover:scale-[1.02] whitespace-nowrap"
            >
              <svg class="w-5 h-5 group-hover:rotate-90 transition-transform duration-300" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2.5" d="M12 4v16m8-8H4" />
              </svg>
              <span class="text-sm">New Note</span>
            </button>
          </div>
        </div>

        <!-- Loading State -->
        <div v-if="notesStore.isLoading && notesStore.notes.length === 0" class="text-center py-16">
          <div class="inline-block animate-spin rounded-full h-10 w-10 border-b-2 border-yellow-500 dark:border-yellow-600"></div>
          <p class="mt-4 text-gray-600 dark:text-dark-text-secondary">Loading notes...</p>
        </div>

        <!-- Empty State -->
        <div v-else-if="displayedNotes.length === 0 && !notesStore.isLoading" class="text-center py-16">
          <svg class="mx-auto h-16 w-16 text-gray-400 dark:text-gray-600 mb-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="1.5" d="M9 12h6m-6 4h6m2 5H7a2 2 0 01-2-2V5a2 2 0 012-2h5.586a1 1 0 01.707.293l5.414 5.414a1 1 0 01.293.707V19a2 2 0 01-2 2z" />
          </svg>
          <p class="text-gray-500 dark:text-dark-text-secondary text-lg font-medium">
            {{ currentView === 'deleted' ? 'No deleted notes' : (currentView === 'folder' ? 'No notes in this folder' : (searchQuery ? 'No notes found' : 'No notes yet')) }}
          </p>
          <p class="text-gray-400 dark:text-gray-600 text-sm mt-2">
            {{ currentView === 'deleted' ? 'Deleted notes will appear here' : (currentView === 'folder' ? 'Create a note in this folder to get started' : (searchQuery ? 'Try a different search term' : 'Create your first note to get started')) }}
          </p>
        </div>

        <!-- Notes Grid - Modern Design with Time Grouping -->
        <div v-else class="space-y-10 animate-fade-in">
          <div v-for="(notes, period) in groupedNotes" :key="period" class="animate-slide-up">
            <!-- Time Period Header -->
            <h2 class="text-xl font-bold text-gray-900 dark:text-dark-text mb-6 flex items-center gap-3">
              <span class="bg-gradient-to-r from-yellow-500 to-amber-500 text-transparent bg-clip-text">{{ period }}</span>
              <div class="flex-1 h-px bg-gradient-to-r from-gray-300 to-transparent dark:from-dark-border dark:to-transparent"></div>
            </h2>

            <!-- Notes Grid for this period -->
            <div class="grid grid-cols-1 sm:grid-cols-2 lg:grid-cols-3 xl:grid-cols-4 gap-5">
              <div
                v-for="note in notes"
                :key="note.id"
                @click="handleNoteClick(note)"
                :class="[
                  'group relative bg-white/90 dark:bg-dark-card/90 backdrop-blur-sm rounded-2xl shadow-soft border border-gray-200/80 dark:border-dark-border/80 hover:shadow-soft-lg hover:scale-[1.02] hover:-translate-y-1 transition-all duration-300 p-5 overflow-hidden animate-scale-in',
                  currentView === 'deleted' ? '' : 'cursor-pointer'
                ]"
                role="button"
                :tabindex="currentView === 'deleted' ? -1 : 0"
                @keydown.enter="currentView !== 'deleted' && handleNoteClick(note)"
                @keydown.space.prevent="currentView !== 'deleted' && handleNoteClick(note)"
                style="position: relative;"
              >
                <!-- Hover Accent Line -->
                <div class="absolute top-0 left-0 right-0 h-1 bg-gradient-to-r from-yellow-400 to-amber-500 opacity-0 group-hover:opacity-100 transition-opacity duration-300"></div>

                <!-- Deleted Badge -->
                <div v-if="currentView === 'deleted'" class="absolute top-3 right-3 px-2 py-1 bg-red-100 dark:bg-red-900/30 text-red-600 dark:text-red-400 text-xs font-semibold rounded-lg">
                  Deleted
                </div>

                <!-- Note Title -->
                <h3 
                  class="text-base font-bold text-gray-900 dark:text-dark-text mb-2.5 line-clamp-2 break-words group-hover:text-yellow-600 dark:group-hover:text-yellow-500 transition-colors duration-300 pointer-events-none"
                  @click.stop
                >
                  {{ stripHtml(note.title) }}
                </h3>

                <!-- Note Content Preview -->
                <p 
                  class="text-sm text-gray-600 dark:text-dark-text-secondary mb-4 line-clamp-3 break-words leading-relaxed pointer-events-none whitespace-pre-line"
                  @click.stop
                >
                  {{ formatContentPreview(note.content) }}
                </p>

                <!-- Note Footer -->
                <div class="flex items-center justify-between text-xs font-medium">
                  <span 
                    class="text-gray-500 dark:text-dark-text-muted flex items-center gap-1.5 pointer-events-none"
                    @click.stop
                  >
                    <svg class="w-3.5 h-3.5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4l3 3m6-3a9 9 0 11-18 0 9 9 0 0118 0z" />
                    </svg>
                    {{ formatDate(currentView === 'deleted' && note.deletedAt ? note.deletedAt : note.updatedAt) }}
                  </span>

                  <!-- Actions (shown on hover) -->
                  <div class="opacity-0 group-hover:opacity-100 transition-all duration-300 flex gap-1.5 transform translate-x-2 group-hover:translate-x-0">
                    <button
                      v-if="currentView === 'deleted'"
                      @click.stop="restoreNote(note.id)"
                      class="p-1.5 text-green-600 dark:text-green-500 hover:bg-green-50 dark:hover:bg-green-900/30 rounded-lg transition-all duration-200 hover:scale-110"
                      title="Restore"
                    >
                      <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 4v5h.582m15.356 2A8.001 8.001 0 004.582 9m0 0H9m11 11v-5h-.581m0 0a8.003 8.003 0 01-15.357-2m15.357 2H15" />
                      </svg>
                    </button>
                    <button
                      v-if="currentView === 'deleted'"
                      @click.stop="confirmPermanentDelete(note.id)"
                      class="p-1.5 text-red-600 dark:text-red-500 hover:bg-red-50 dark:hover:bg-red-900/30 rounded-lg transition-all duration-200 hover:scale-110"
                      title="Permanently Delete"
                    >
                      <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
                      </svg>
                    </button>
                    <button
                      v-else
                      @click.stop="confirmDelete(note.id)"
                      class="p-1.5 text-red-600 dark:text-red-500 hover:bg-red-50 dark:hover:bg-red-900/30 rounded-lg transition-all duration-200 hover:scale-110"
                      title="Delete"
                    >
                      <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
                      </svg>
                    </button>
                  </div>
                </div>
              </div>
            </div>
          </div>
        </div>
      </div>
    </main>

    <!-- Create/Edit Note Panel - Simple Design -->
    <div
      v-if="showModal"
      class="fixed inset-y-0 right-0 bg-white dark:bg-dark-card z-50 flex flex-col"
      :class="[
        'w-full',
        sidebarVisible 
          ? 'lg:w-[calc(100%-18rem)]' 
          : 'lg:w-full'
      ]"
      style="pointer-events: auto;"
    >
      <!-- Simple Header -->
      <div class="px-4 sm:px-6 py-3 flex items-center justify-between gap-4">
          <button
            @click="closeModal"
            :disabled="isSaving"
            class="p-1.5 text-gray-500 dark:text-gray-400 hover:text-gray-700 dark:hover:text-gray-200 disabled:opacity-40 disabled:cursor-not-allowed transition-colors flex-shrink-0"
            aria-label="Close"
          >
          <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
            <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 19l-7-7 7-7" />
            </svg>
          </button>
          
          <!-- Rich Text Editor Toolbar - Compact Design -->
          <div class="flex-1 max-w-2xl bg-gray-100 dark:bg-gray-800 rounded-lg border border-gray-200 dark:border-gray-700 p-1.5 overflow-x-auto" style="overflow-y: visible;">
            <div class="flex items-center gap-1 flex-nowrap justify-center">
                  <!-- Undo/Redo Buttons -->
                  <div class="flex items-center gap-1 border-r border-gray-300 dark:border-gray-600 pr-2 mr-2">
                    <button
                      type="button"
                      @click="editor?.chain().focus().undo().run()"
                      :disabled="!editor?.can().undo()"
                      :class="[
                        'p-1.5 rounded transition-colors text-gray-700 dark:text-white',
                        editor?.can().undo()
                          ? 'hover:bg-gray-200 dark:hover:bg-gray-700'
                          : 'opacity-40 cursor-not-allowed'
                      ]"
                      title="Undo"
                    >
                      <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 10h10a8 8 0 018 8v2M3 10l6 6m-6-6l6-6" />
                      </svg>
                    </button>
                    <button
                      type="button"
                      @click="editor?.chain().focus().redo().run()"
                      :disabled="!editor?.can().redo()"
                      :class="[
                        'p-1.5 rounded transition-colors text-gray-700 dark:text-white',
                        editor?.can().redo()
                          ? 'hover:bg-gray-200 dark:hover:bg-gray-700'
                          : 'opacity-40 cursor-not-allowed'
                      ]"
                      title="Redo"
                    >
                      <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M21 10h-10a8 8 0 00-8 8v2M21 10l-6 6m6-6l-6-6" />
                      </svg>
                    </button>
                  </div>
                  
                  <!-- Formatting Buttons -->
                  <div class="flex items-center gap-1 border-r border-gray-300 dark:border-gray-600 pr-2 mr-2">
                    <button
                      type="button"
                    @click="applyToActiveEditor((e) => e.chain().focus().toggleBold().run())"
                    :class="[
                    'p-1.5 rounded hover:bg-gray-200 dark:hover:bg-gray-700 transition-colors text-gray-700 dark:text-white',
                      (editor?.isActive('bold') || titleEditor?.isActive('bold')) ? 'bg-gray-300 dark:bg-gray-600' : ''
                    ]"
                      title="Bold"
                    >
                      <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 4h8a4 4 0 014 4 4 4 0 01-4 4H6z" />
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 12h8a4 4 0 014 4 4 4 0 01-4 4H6z" />
                      </svg>
                    </button>
                    <button
                      type="button"
                    @click="applyToActiveEditor((e) => e.chain().focus().toggleItalic().run())"
                    :class="[
                    'p-1.5 rounded hover:bg-gray-200 dark:hover:bg-gray-700 transition-colors text-gray-700 dark:text-white',
                      (editor?.isActive('italic') || titleEditor?.isActive('italic')) ? 'bg-gray-300 dark:bg-gray-600' : ''
                    ]"
                      title="Italic"
                    >
                      <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M10 20l4-16m4 4l4 4-4 4M6 16l-4-4 4-4" />
                      </svg>
                    </button>
                    <button
                      type="button"
                    @click="applyToActiveEditor((e) => e.chain().focus().toggleUnderline().run())"
                    :class="[
                    'p-1.5 rounded hover:bg-gray-200 dark:hover:bg-gray-700 transition-colors text-gray-700 dark:text-white',
                      (editor?.isActive('underline') || titleEditor?.isActive('underline')) ? 'bg-gray-300 dark:bg-gray-600' : ''
                    ]"
                      title="Underline"
                    >
                      <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 12h14M5 12a2 2 0 01-2-2V6a2 2 0 012-2h14a2 2 0 012 2v4a2 2 0 01-2 2M5 12a2 2 0 00-2 2v4a2 2 0 002 2h14a2 2 0 002-2v-4a2 2 0 00-2-2m-2-4h.01M17 16h.01" />
                      </svg>
                    </button>
                    <button
                      type="button"
                    @click="applyToActiveEditor((e) => e.chain().focus().toggleStrike().run())"
                    :class="[
                    'p-1.5 rounded hover:bg-gray-200 dark:hover:bg-gray-700 transition-colors text-gray-700 dark:text-white',
                      (editor?.isActive('strike') || titleEditor?.isActive('strike')) ? 'bg-gray-300 dark:bg-gray-600' : ''
                    ]"
                      title="Strikethrough"
                    >
                      <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 12h14" />
                      </svg>
                </button>
                    <!-- Highlight Button with Dropdown -->
                    <div class="relative" ref="highlightDropdownRef">
                      <button
                        type="button"
                        @click="toggleHighlightDropdown"
                        :class="[
                          'p-1.5 rounded hover:bg-gray-200 dark:hover:bg-gray-700 transition-colors text-gray-700 dark:text-white',
                          (editor?.isActive('highlight') || titleEditor?.isActive('highlight')) ? 'bg-gray-300 dark:bg-gray-600' : ''
                        ]"
                        title="Highlight"
                      >
                        <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M7 21a4 4 0 01-4-4V5a2 2 0 012-2h4a2 2 0 012 2v12a4 4 0 01-4 4zm0 0h12a2 2 0 002-2v-4a2 2 0 00-2-2h-2.343M11 7.343l1.657-1.657a2 2 0 012.828 0l2.829 2.829a2 2 0 010 2.828l-8.486 8.485M7 17h.01" />
                        </svg>
                      </button>
                      
                      <!-- Highlight Color Dropdown -->
                      <Teleport to="body">
                        <div
                          v-if="showHighlightDropdown"
                          data-highlight-dropdown
                          class="fixed bg-gray-800 dark:bg-gray-700 rounded-lg shadow-xl p-2 z-[9999] flex flex-col gap-1 min-w-[120px]"
                          :style="{
                            top: `${highlightDropdownPosition.top}px`,
                            left: `${highlightDropdownPosition.left}px`
                          }"
                        >
                          <button
                            type="button"
                            @click="applyHighlightColor('purple')"
                            class="flex items-center gap-2 px-2 py-1.5 rounded hover:bg-gray-700 dark:hover:bg-gray-600 transition-colors text-left w-full group"
                          >
                            <span class="w-4 h-4 rounded-full bg-purple-500 flex-shrink-0"></span>
                            <span class="text-white dark:text-gray-100 text-sm">Purple</span>
                          </button>
                          <button
                            type="button"
                            @click="applyHighlightColor('pink')"
                            class="flex items-center gap-2 px-2 py-1.5 rounded hover:bg-gray-700 dark:hover:bg-gray-600 transition-colors text-left w-full group"
                          >
                            <span class="w-4 h-4 rounded-full bg-pink-500 flex-shrink-0"></span>
                            <span class="text-white dark:text-gray-100 text-sm">Pink</span>
                          </button>
                          <button
                            type="button"
                            @click="applyHighlightColor('orange')"
                            class="flex items-center gap-2 px-2 py-1.5 rounded hover:bg-gray-700 dark:hover:bg-gray-600 transition-colors text-left w-full group"
                          >
                            <span class="w-4 h-4 rounded-full bg-orange-500 flex-shrink-0"></span>
                            <span class="text-white dark:text-gray-100 text-sm">Orange</span>
                          </button>
                          <button
                            type="button"
                            @click="applyHighlightColor('mint')"
                            class="flex items-center gap-2 px-2 py-1.5 rounded hover:bg-gray-700 dark:hover:bg-gray-600 transition-colors text-left w-full group"
                          >
                            <span class="w-4 h-4 rounded-full bg-emerald-400 flex-shrink-0"></span>
                            <span class="text-white dark:text-gray-100 text-sm">Mint</span>
                          </button>
                          <button
                            type="button"
                            @click="applyHighlightColor('blue')"
                            class="flex items-center gap-2 px-2 py-1.5 rounded hover:bg-gray-700 dark:hover:bg-gray-600 transition-colors text-left w-full group"
                          >
                            <span class="w-4 h-4 rounded-full bg-blue-500 flex-shrink-0"></span>
                            <span class="text-white dark:text-gray-100 text-sm">Blue</span>
                          </button>
                        </div>
                      </Teleport>
                    </div>
                  </div>

                  <!-- List Buttons -->
                  <div class="flex items-center gap-1 border-r border-gray-300 dark:border-gray-600 pr-2 mr-2">
                    <button
                      type="button"
                      @click="handleToggleBulletList"
                      :class="[
                    'p-1.5 rounded hover:bg-gray-200 dark:hover:bg-gray-700 transition-colors text-gray-700 dark:text-white',
                        ((editor?.isActive('bulletList') || titleEditor?.isActive('bulletList')) && !isDashListActive()) ? 'bg-gray-300 dark:bg-gray-600' : ''
                      ]"
                      title="Bullet List"
                    >
                      <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M8 6h13M8 12h13m-13 6h13M3 6h.01M3 12h.01M3 18h.01" />
                      </svg>
                    </button>
                    <button
                      type="button"
                      @click="handleToggleDashList"
                      :class="[
                    'p-1.5 rounded hover:bg-gray-200 dark:hover:bg-gray-700 transition-colors text-gray-700 dark:text-white',
                        isDashListActive() || (titleEditor?.isActive('bulletList') && titleEditor === getActiveEditor()) ? 'bg-gray-300 dark:bg-gray-600' : ''
                      ]"
                      title="Dash List"
                    >
                      <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 12h14" />
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 12h14" transform="translate(0, 6)" />
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 12h14" transform="translate(0, 12)" />
                      </svg>
                    </button>
                    <button
                      type="button"
                    @click="applyToActiveEditor((e) => e.chain().focus().toggleOrderedList().run())"
                    :class="[
                    'p-1.5 rounded hover:bg-gray-200 dark:hover:bg-gray-700 transition-colors text-gray-700 dark:text-white',
                      (editor?.isActive('orderedList') || titleEditor?.isActive('orderedList')) ? 'bg-gray-300 dark:bg-gray-600' : ''
                    ]"
                      title="Numbered List"
                    >
                      <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M7 20l4-16m2 16l4-16M6 9h14M4 15h14" />
                      </svg>
                    </button>
                  </div>

              <!-- Media & Content Buttons -->
              <div class="flex items-center gap-1 border-r border-gray-300 dark:border-gray-600 pr-2 mr-2">
                  <button
                    type="button"
                    @click="handleAttachImage"
                  class="p-1.5 rounded hover:bg-gray-200 dark:hover:bg-gray-700 transition-colors text-gray-700 dark:text-white"
                    title="Attach Image"
                  >
                    <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M4 16l4.586-4.586a2 2 0 012.828 0L16 16m-2-2l1.586-1.586a2 2 0 012.828 0L20 14m-6-6h.01M6 20h12a2 2 0 002-2V6a2 2 0 00-2-2H6a2 2 0 00-2 2v12a2 2 0 002 2z" />
                    </svg>
                  </button>

                  <button
                    type="button"
                    @click="applyToActiveEditor((e) => e.chain().focus().toggleTaskList().run())"
                    :class="[
                    'p-1.5 rounded hover:bg-gray-200 dark:hover:bg-gray-700 transition-colors text-gray-700 dark:text-white',
                      (editor?.isActive('taskList') || titleEditor?.isActive('taskList')) ? 'bg-gray-300 dark:bg-gray-600' : ''
                    ]"
                    title="Checklist"
                  >
                    <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M9 5H7a2 2 0 00-2 2v12a2 2 0 002 2h10a2 2 0 002-2V7a2 2 0 00-2-2h-2M9 5a2 2 0 002 2h2a2 2 0 002-2M9 5a2 2 0 012-2h2a2 2 0 012 2m-6 9l2 2 4-4" />
                    </svg>
                  </button>

                  <button
                    type="button"
                    @click="handleInsertTable"
                    :class="[
                      'p-1.5 rounded hover:bg-gray-200 dark:hover:bg-gray-700 transition-colors text-gray-700 dark:text-white',
                      editor?.isActive('table') ? 'bg-gray-300 dark:bg-gray-600' : ''
                    ]"
                    title="Insert Table"
                  >
                    <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 10h18M3 14h18m-9-4v8m-7 0h14a2 2 0 002-2V8a2 2 0 00-2-2H5a2 2 0 00-2 2v8a2 2 0 002 2z" />
                    </svg>
                  </button>

                  <button
                    type="button"
                    @click="handleAttachFile"
                  class="p-1.5 rounded hover:bg-gray-200 dark:hover:bg-gray-700 transition-colors text-gray-700 dark:text-white"
                    title="Attach File"
                  >
                    <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15.172 7l-6.586 6.586a2 2 0 102.828 2.828l6.414-6.586a4 4 0 00-5.656-5.656l-6.415 6.585a6 6 0 108.486 8.486L20.5 13" />
                    </svg>
                  </button>
              </div>

                  <!-- Share Buttons -->
                  <div class="flex items-center gap-1 border-l border-gray-300 dark:border-gray-600 pl-2 ml-2">
                    <button
                      type="button"
                      @click="handleShareEmail"
                  class="p-1.5 rounded hover:bg-gray-200 dark:hover:bg-gray-700 transition-colors text-gray-700 dark:text-white"
                      title="Share via Email"
                    >
                      <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 8l7.89 5.26a2 2 0 002.22 0L21 8M5 19h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z" />
                      </svg>
                    </button>
                    <button
                      type="button"
                      @click="handleShareTelegram"
                  class="p-1.5 rounded hover:bg-gray-200 dark:hover:bg-gray-700 transition-colors text-gray-700 dark:text-white"
                      title="Share via Telegram"
                    >
                      <svg class="w-4 h-4" fill="currentColor" viewBox="0 0 24 24">
                        <path d="M11.944 0A12 12 0 0 0 0 12a12 12 0 0 0 12 12 12 12 0 0 0 12-12A12 12 0 0 0 12 0a12 12 0 0 0-.056 0zm4.962 7.224c.1-.002.321.023.465.14a.506.506 0 0 1 .171.325c.016.093.036.306.02.472-.18 1.898-.962 6.502-1.36 8.627-.168.9-.499 1.201-.82 1.23-.696.065-1.225-.46-1.9-.902-1.056-.693-1.653-1.124-2.678-1.8-1.185-.78-.417-1.21.258-1.91.177-.184 3.247-2.977 3.307-3.23.007-.032.014-.15-.056-.212s-.174-.041-.249-.024c-.106.024-1.793 1.14-5.061 3.345-.48.33-.913.49-1.302.48-.428-.008-1.252-.241-1.865-.44-.752-.245-1.349-.374-1.297-.789.027-.216.325-.437.893-.663 3.498-1.524 5.83-2.529 6.998-3.014 3.332-1.386 4.025-1.627 4.476-1.635z"/>
                      </svg>
                    </button>
                  </div>
                </div>
              </div>
          
        <div class="flex items-center gap-3 flex-shrink-0">
          <!-- Auto-save status -->
          <div v-if="isSaving" class="flex items-center gap-2 text-xs text-gray-500 dark:text-gray-400">
            <svg class="w-4 h-4 animate-spin" fill="none" viewBox="0 0 24 24">
              <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
              <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
            </svg>
            <span>Saving...</span>
          </div>
          <div v-else-if="lastSaved" class="text-xs text-gray-500 dark:text-gray-400">
            Saved
          </div>
          <button
            @click="closeModal"
            :disabled="isSaving"
            class="px-4 py-1.5 text-sm font-medium text-yellow-600 dark:text-yellow-500 hover:text-yellow-700 dark:hover:text-yellow-400 disabled:opacity-40 disabled:cursor-not-allowed transition-colors"
          >
            Close
          </button>
        </div>
        </div>

      <!-- Title Error Notification -->
      <div
        v-if="titleErrorMessage"
        class="mx-6 mt-4 bg-yellow-50 dark:bg-yellow-900/20 border border-yellow-200 dark:border-yellow-800 text-yellow-700 dark:text-yellow-400 px-4 py-3 rounded-xl text-sm flex items-center gap-2 animate-fade-in"
        role="alert"
      >
        <svg class="w-5 h-5 flex-shrink-0" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
        </svg>
        <span>{{ titleErrorMessage }}</span>
        </div>

      <!-- Simple Content Area -->
      <div class="flex-1 overflow-y-auto flex flex-col">
        <form @submit.prevent="handleSubmit" @keydown.enter="handleFormKeydown" class="h-full flex flex-col">
          <!-- Note Form: Title -> Content -->
          <div class="flex-1 flex flex-col">
            <!-- Title at top -->
            <div class="px-4 sm:px-6 pt-4 pb-2">
              <label class="block text-sm font-medium text-gray-500 dark:text-gray-400 mb-1">Title</label>
              
              <!-- Title Editor -->
              <div 
                :class="[
                  'border rounded-lg p-3 h-12 min-h-[44px]',
                  titleError ? 'border-red-500 dark:border-red-400' : 'border-gray-300 dark:border-dark-border'
                ]"
                @click="titleEditor?.commands.focus()"
              >
                <EditorContent :editor="titleEditor" class="title-editor" />
              </div>
              <p v-if="titleError" class="mt-1 text-xs text-red-600 dark:text-red-400">
                Title is required
              </p>
            </div>

            <!-- Content at bottom -->
            <div class="flex-1 px-4 sm:px-6 pb-6 pt-4 min-h-0 flex flex-col">
              <label class="block text-sm font-medium text-gray-500 dark:text-gray-400 mb-2">Content</label>

              <!-- TipTap Editor -->
              <div class="flex-1 border border-gray-300 dark:border-dark-border rounded-lg overflow-hidden">
                <EditorContent :editor="editor" class="prose dark:prose-invert max-w-none h-full" />
            </div>
              
              <!-- Hidden file inputs -->
              <input
                ref="imageInput"
                type="file"
                accept="image/*"
                @change="handleImageUpload"
                class="hidden"
              />
              <input
                ref="fileInput"
                type="file"
                @change="handleFileUpload"
                class="hidden"
              />
            </div>
            </div>
          </form>
      </div>
    </div>

    <!-- Delete Confirmation Modal - Modern Design -->
    <div
      v-if="showDeleteModal"
      class="fixed inset-0 bg-black/60 dark:bg-black/80 flex items-center justify-center p-4 z-50 backdrop-blur-md animate-fade-in"
      @click.self="closeDeleteModal"
    >
      <div class="bg-white/95 dark:bg-dark-card/95 backdrop-blur-xl rounded-3xl shadow-2xl max-w-md w-full p-8 border-2 border-red-200/50 dark:border-red-900/50 animate-scale-in">
        <div class="flex items-center gap-4 mb-6">
          <div class="w-14 h-14 rounded-2xl bg-gradient-to-br from-red-500 to-red-600 flex items-center justify-center shadow-lg">
            <svg class="w-8 h-8 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 9v2m0 4h.01m-6.938 4h13.856c1.54 0 2.502-1.667 1.732-3L13.732 4c-.77-1.333-2.694-1.333-3.464 0L3.34 16c-.77 1.333.192 3 1.732 3z" />
            </svg>
          </div>
          <div>
            <h2 class="text-2xl font-bold text-gray-900 dark:text-dark-text">
              {{ currentView === 'deleted' ? 'Permanently Delete Note?' : 'Delete Note?' }}
            </h2>
            <p class="text-sm text-gray-500 dark:text-dark-text-muted mt-1">
              {{ currentView === 'deleted' ? 'This action cannot be undone' : 'This will move the note to Recently Deleted' }}
            </p>
          </div>
        </div>

        <p class="text-gray-600 dark:text-dark-text-secondary mb-8 leading-relaxed">
          {{ currentView === 'deleted' 
            ? 'This note will be permanently deleted and cannot be recovered. Are you sure you want to continue?'
            : 'This note will be moved to Recently Deleted. You can restore it later if needed.' }}
        </p>

        <div class="flex gap-3">
          <button
            @click="closeDeleteModal"
            class="flex-1 px-5 py-3 text-sm font-semibold text-gray-700 dark:text-dark-text-secondary hover:text-gray-900 dark:hover:text-dark-text hover:bg-gray-100/80 dark:hover:bg-dark-hover/80 rounded-xl transition-all duration-300 border-2 border-gray-200 dark:border-dark-border"
          >
            Cancel
          </button>
          <button
            @click="currentView === 'deleted' ? handlePermanentDelete() : handleDelete()"
            :disabled="notesStore.isLoading"
            class="flex-1 px-5 py-3 text-sm font-semibold text-white bg-gradient-to-r from-red-600 to-red-700 hover:from-red-700 hover:to-red-800 rounded-xl disabled:opacity-50 disabled:cursor-not-allowed transition-all duration-300 shadow-lg hover:shadow-xl hover:scale-105"
          >
            {{ notesStore.isLoading 
              ? (currentView === 'deleted' ? 'Deleting...' : 'Deleting...') 
              : (currentView === 'deleted' ? 'Permanently Delete' : 'Delete') }}
          </button>
        </div>
      </div>
    </div>

    <!-- User Management Modal -->
    <div
      v-if="showUserModal"
      class="fixed inset-0 bg-black/60 dark:bg-black/80 flex items-center justify-center p-4 z-50 backdrop-blur-md animate-fade-in"
      @click.self="closeUserModal"
    >
      <div class="bg-white dark:bg-dark-card backdrop-blur-xl rounded-3xl shadow-2xl max-w-2xl w-full max-h-[90vh] overflow-hidden border border-gray-200/50 dark:border-dark-border/50 animate-scale-in">
        <!-- Modal Header -->
        <div class="px-4 sm:px-6 lg:px-8 py-4 sm:py-6 border-b border-gray-200/50 dark:border-dark-border/50 bg-gradient-to-r from-gray-50/50 to-white/50 dark:from-dark-bg-secondary/50 dark:to-dark-card/50">
          <div class="flex items-center justify-between mb-6">
            <div class="flex items-center gap-4">
              <div class="w-14 h-14 rounded-2xl bg-gradient-to-br from-yellow-400 to-amber-500 flex items-center justify-center shadow-lg">
                <svg class="w-7 h-7 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
                </svg>
              </div>
              <div>
                <h2 class="text-2xl font-bold text-gray-900 dark:text-white">Account Settings</h2>
                <p class="text-sm text-gray-600 dark:text-gray-300 mt-1">Manage your profile and account preferences</p>
              </div>
            </div>
            <button
              @click="closeUserModal"
              class="p-2 text-gray-500 dark:text-gray-400 hover:text-gray-700 dark:hover:text-gray-200 hover:bg-gray-100 dark:hover:bg-gray-700 rounded-lg transition-all duration-200"
            >
              <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
              </svg>
            </button>
          </div>

          <!-- Tabs Navigation -->
          <div class="flex gap-2 border-b border-gray-200 dark:border-dark-border">
            <button
              @click="activeTab = 'profile'"
              :class="[
                'px-3 sm:px-6 py-3 text-sm font-semibold transition-all duration-200 border-b-2',
                activeTab === 'profile'
                  ? 'text-yellow-600 dark:text-yellow-400 border-yellow-500 dark:border-yellow-400'
                  : 'text-gray-600 dark:text-gray-400 border-transparent hover:text-gray-800 dark:hover:text-gray-200'
              ]"
            >
              <div class="flex items-center gap-2">
                <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
                </svg>
                Profile
              </div>
            </button>
            <button
              @click="activeTab = 'security'"
              :class="[
                'px-3 sm:px-6 py-3 text-sm font-semibold transition-all duration-200 border-b-2',
                activeTab === 'security'
                  ? 'text-yellow-600 dark:text-yellow-400 border-yellow-500 dark:border-yellow-400'
                  : 'text-gray-600 dark:text-gray-400 border-transparent hover:text-gray-800 dark:hover:text-gray-200'
              ]"
            >
              <div class="flex items-center gap-2">
                <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 15v2m-6 4h12a2 2 0 002-2v-6a2 2 0 00-2-2H6a2 2 0 00-2 2v6a2 2 0 002 2zm10-10V7a4 4 0 00-8 0v4h8z" />
                </svg>
                Security
              </div>
            </button>
          </div>
        </div>

        <!-- Modal Body -->
        <div class="p-8 overflow-y-auto max-h-[calc(90vh-280px)]">
          <!-- Success Message -->
          <div v-if="successMessage" class="mb-6 bg-green-50 dark:bg-green-900/20 border border-green-200 dark:border-green-800 text-green-700 dark:text-green-400 px-4 py-3 rounded-xl text-sm flex items-center gap-2">
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7" />
            </svg>
            {{ successMessage }}
          </div>

          <!-- Error Message -->
          <div v-if="authStore.error" class="mb-6 bg-red-50 dark:bg-red-900/20 border border-red-200 dark:border-red-800 text-red-700 dark:text-red-400 px-4 py-3 rounded-xl text-sm flex items-center gap-2">
            <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
              <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 8v4m0 4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
            </svg>
            {{ authStore.error }}
          </div>

          <!-- Profile Tab -->
          <div v-if="activeTab === 'profile'" class="space-y-8">
            <!-- Profile Information Section -->
            <div class="bg-gray-50 dark:bg-dark-bg-secondary/50 rounded-2xl p-6 border border-gray-200/50 dark:border-dark-border/50">
              <div class="flex items-center gap-3 mb-6">
                <div class="w-10 h-10 rounded-xl bg-yellow-100 dark:bg-yellow-900/30 flex items-center justify-center">
                  <svg class="w-5 h-5 text-yellow-600 dark:text-yellow-500" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
                  </svg>
                </div>
                <div>
                  <h3 class="text-lg font-bold text-gray-900 dark:text-white">Personal Information</h3>
                  <p class="text-sm text-gray-700 dark:text-gray-300 font-medium">Update your account details</p>
                </div>
              </div>
              <form @submit.prevent="handleUpdateProfile" class="space-y-5">
                <div>
                  <label for="profile-name" class="block text-sm font-bold text-gray-900 dark:text-white mb-2.5">
                    Full Name
                  </label>
                  <div class="relative">
                    <div class="absolute inset-y-0 left-0 pl-4 flex items-center pointer-events-none">
                      <svg class="w-5 h-5 text-gray-500 dark:text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M16 7a4 4 0 11-8 0 4 4 0 018 0zM12 14a7 7 0 00-7 7h14a7 7 0 00-7-7z" />
                      </svg>
                    </div>
                    <input
                      id="profile-name"
                      v-model="profileForm.name"
                      type="text"
                      required
                      class="w-full pl-12 pr-4 py-3.5 border-2 border-gray-300 dark:border-gray-600 rounded-xl bg-white dark:bg-gray-800 text-gray-900 dark:text-gray-100 placeholder-gray-500 dark:placeholder-gray-500 focus:ring-2 focus:ring-yellow-500 dark:focus:ring-yellow-600 focus:border-yellow-500 dark:focus:border-yellow-600 transition-all duration-300"
                      placeholder="Enter your full name"
                    />
                  </div>
                </div>
                <div>
                  <label for="profile-email" class="block text-sm font-bold text-gray-900 dark:text-white mb-2.5">
                    Email Address
                  </label>
                  <div class="relative">
                    <div class="absolute inset-y-0 left-0 pl-4 flex items-center pointer-events-none">
                      <svg class="w-5 h-5 text-gray-500 dark:text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 8l7.89 5.26a2 2 0 002.22 0L21 8M5 19h14a2 2 0 002-2V7a2 2 0 00-2-2H5a2 2 0 00-2 2v10a2 2 0 002 2z" />
                      </svg>
                    </div>
                    <input
                      id="profile-email"
                      v-model="profileForm.email"
                      type="email"
                      required
                      class="w-full pl-12 pr-4 py-3.5 border-2 border-gray-300 dark:border-gray-600 rounded-xl bg-white dark:bg-gray-800 text-gray-900 dark:text-gray-100 placeholder-gray-500 dark:placeholder-gray-500 focus:ring-2 focus:ring-yellow-500 dark:focus:ring-yellow-600 focus:border-yellow-500 dark:focus:border-yellow-600 transition-all duration-300"
                      placeholder="your.email@example.com"
                    />
                  </div>
                </div>
                <button
                  type="submit"
                  :disabled="authStore.isLoading"
                  class="w-full px-4 sm:px-6 py-3 sm:py-3.5 text-sm font-semibold text-white bg-gradient-to-r from-yellow-500 to-amber-500 hover:from-yellow-600 hover:to-amber-600 rounded-xl disabled:opacity-50 disabled:cursor-not-allowed transition-all duration-300 shadow-md hover:shadow-lg flex items-center justify-center gap-2"
                >
                  <svg v-if="!authStore.isLoading" class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7" />
                  </svg>
                  <svg v-else class="w-5 h-5 animate-spin" fill="none" viewBox="0 0 24 24">
                    <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
                    <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
                  </svg>
                  {{ authStore.isLoading ? 'Saving Changes...' : 'Save Changes' }}
                </button>
              </form>
            </div>
          </div>

          <!-- Security Tab -->
          <div v-if="activeTab === 'security'" class="space-y-8">
            <div class="bg-gray-50 dark:bg-dark-bg-secondary/50 rounded-2xl p-6 border border-gray-200/50 dark:border-dark-border/50">
              <div class="flex items-center gap-3 mb-6">
                <div class="w-10 h-10 rounded-xl bg-yellow-100 dark:bg-yellow-900/30 flex items-center justify-center">
                  <svg class="w-5 h-5 text-yellow-600 dark:text-yellow-500" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 15v2m-6 4h12a2 2 0 002-2v-6a2 2 0 00-2-2H6a2 2 0 00-2 2v6a2 2 0 002 2zm10-10V7a4 4 0 00-8 0v4h8z" />
                  </svg>
                </div>
                <div>
                  <h3 class="text-lg font-bold text-gray-900 dark:text-white">Change Password</h3>
                  <p class="text-sm text-gray-700 dark:text-gray-300 font-medium">Update your password to keep your account secure</p>
                </div>
              </div>
              <form @submit.prevent="handleChangePassword" class="space-y-5">
                <div>
                  <label for="current-password" class="block text-sm font-bold text-gray-900 dark:text-white mb-2.5">
                    Current Password
                  </label>
                  <div class="relative">
                    <div class="absolute inset-y-0 left-0 pl-4 flex items-center pointer-events-none">
                      <svg class="w-5 h-5 text-gray-500 dark:text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M12 15v2m-6 4h12a2 2 0 002-2v-6a2 2 0 00-2-2H6a2 2 0 00-2 2v6a2 2 0 002 2zm10-10V7a4 4 0 00-8 0v4h8z" />
                      </svg>
                    </div>
                    <input
                      id="current-password"
                      v-model="passwordForm.currentPassword"
                      :type="showCurrentPassword ? 'text' : 'password'"
                      required
                      class="w-full pl-12 pr-12 py-3.5 border-2 border-gray-300 dark:border-gray-600 rounded-xl bg-white dark:bg-gray-800 text-gray-900 dark:text-gray-100 placeholder-gray-500 dark:placeholder-gray-500 focus:ring-2 focus:ring-yellow-500 dark:focus:ring-yellow-600 focus:border-yellow-500 dark:focus:border-yellow-600 transition-all duration-300"
                      placeholder="Enter your current password"
                    />
                    <button
                      type="button"
                      @click="showCurrentPassword = !showCurrentPassword"
                      class="absolute inset-y-0 right-0 pr-4 flex items-center justify-center text-gray-600 dark:text-gray-400 hover:text-gray-900 dark:hover:text-white transition-colors z-20 cursor-pointer focus:outline-none focus:ring-2 focus:ring-yellow-500 rounded-r-xl"
                      aria-label="Toggle password visibility"
                      tabindex="0"
                    >
                      <svg v-if="!showCurrentPassword" class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24" stroke-width="2">
                        <path stroke-linecap="round" stroke-linejoin="round" d="M15 12a3 3 0 11-6 0 3 3 0 016 0z" />
                        <path stroke-linecap="round" stroke-linejoin="round" d="M2.458 12C3.732 7.943 7.523 5 12 5c4.478 0 8.268 2.943 9.542 7-1.274 4.057-5.064 7-9.542 7-4.477 0-8.268-2.943-9.542-7z" />
                      </svg>
                      <svg v-else class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24" stroke-width="2">
                        <path stroke-linecap="round" stroke-linejoin="round" d="M13.875 18.825A10.05 10.05 0 0112 19c-4.478 0-8.268-2.943-9.543-7a9.97 9.97 0 011.563-3.029m5.858.908a3 3 0 114.243 4.243M9.878 9.878l4.242 4.242M9.88 9.88l-3.29-3.29m7.532 7.532l3.29 3.29M3 3l3.59 3.59m0 0A9.953 9.953 0 0112 5c4.478 0 8.268 2.943 9.543 7a10.025 10.025 0 01-4.132 5.411m0 0L21 21" />
                      </svg>
                    </button>
                  </div>
                </div>
                <div>
                  <label for="new-password" class="block text-sm font-bold text-gray-900 dark:text-white mb-2.5">
                    New Password
                  </label>
                  <div class="relative">
                    <div class="absolute inset-y-0 left-0 pl-4 flex items-center pointer-events-none">
                      <svg class="w-5 h-5 text-gray-500 dark:text-gray-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                        <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M15 7a2 2 0 012 2m4 0a6 6 0 01-7.743 5.743L11 17H9v2H7v2H4a1 1 0 01-1-1v-2.586a1 1 0 01.293-.707l5.964-5.964A6 6 0 1121 9z" />
                      </svg>
                    </div>
                    <input
                      id="new-password"
                      v-model="passwordForm.newPassword"
                      :type="showNewPassword ? 'text' : 'password'"
                      required
                      minlength="6"
                      class="w-full pl-12 pr-12 py-3.5 border-2 border-gray-300 dark:border-gray-600 rounded-xl bg-white dark:bg-gray-800 text-gray-900 dark:text-gray-100 placeholder-gray-500 dark:placeholder-gray-500 focus:ring-2 focus:ring-yellow-500 dark:focus:ring-yellow-600 focus:border-yellow-500 dark:focus:border-yellow-600 transition-all duration-300"
                      placeholder="Enter new password (min 6 characters)"
                    />
                    <button
                      type="button"
                      @click="showNewPassword = !showNewPassword"
                      class="absolute inset-y-0 right-0 pr-4 flex items-center justify-center text-gray-600 dark:text-gray-400 hover:text-gray-900 dark:hover:text-white transition-colors z-20 cursor-pointer focus:outline-none focus:ring-2 focus:ring-yellow-500 rounded-r-xl"
                      aria-label="Toggle password visibility"
                      tabindex="0"
                    >
                      <svg v-if="!showNewPassword" class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24" stroke-width="2">
                        <path stroke-linecap="round" stroke-linejoin="round" d="M15 12a3 3 0 11-6 0 3 3 0 016 0z" />
                        <path stroke-linecap="round" stroke-linejoin="round" d="M2.458 12C3.732 7.943 7.523 5 12 5c4.478 0 8.268 2.943 9.542 7-1.274 4.057-5.064 7-9.542 7-4.477 0-8.268-2.943-9.542-7z" />
                      </svg>
                      <svg v-else class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24" stroke-width="2">
                        <path stroke-linecap="round" stroke-linejoin="round" d="M13.875 18.825A10.05 10.05 0 0112 19c-4.478 0-8.268-2.943-9.543-7a9.97 9.97 0 011.563-3.029m5.858.908a3 3 0 114.243 4.243M9.878 9.878l4.242 4.242M9.88 9.88l-3.29-3.29m7.532 7.532l3.29 3.29M3 3l3.59 3.59m0 0A9.953 9.953 0 0112 5c4.478 0 8.268 2.943 9.543 7a10.025 10.025 0 01-4.132 5.411m0 0L21 21" />
                      </svg>
                    </button>
                  </div>
                  <p class="text-xs text-gray-600 dark:text-gray-400 mt-2 flex items-center gap-1 font-medium">
                    <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                      <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M13 16h-1v-4h-1m1-4h.01M21 12a9 9 0 11-18 0 9 9 0 0118 0z" />
                    </svg>
                    Password must be at least 6 characters long
                  </p>
                </div>
                <button
                  type="submit"
                  :disabled="authStore.isLoading"
                  class="w-full px-4 sm:px-6 py-3 sm:py-3.5 text-sm font-semibold text-white bg-gradient-to-r from-yellow-500 to-amber-500 hover:from-yellow-600 hover:to-amber-600 rounded-xl disabled:opacity-50 disabled:cursor-not-allowed transition-all duration-300 shadow-md hover:shadow-lg flex items-center justify-center gap-2"
                >
                  <svg v-if="!authStore.isLoading" class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M5 13l4 4L19 7" />
                  </svg>
                  <svg v-else class="w-5 h-5 animate-spin" fill="none" viewBox="0 0 24 24">
                    <circle class="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" stroke-width="4"></circle>
                    <path class="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
                  </svg>
                  {{ authStore.isLoading ? 'Updating Password...' : 'Update Password' }}
                </button>
              </form>
            </div>

            <!-- Logout Section -->
            <div class="bg-red-50 dark:bg-red-900/10 rounded-2xl p-6 border border-red-200/50 dark:border-red-800/50">
              <div class="flex items-center gap-3 mb-4">
                <div class="w-10 h-10 rounded-xl bg-red-100 dark:bg-red-900/30 flex items-center justify-center">
                  <svg class="w-5 h-5 text-red-600 dark:text-red-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                    <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 16l4-4m0 0l-4-4m4 4H7m6 4v1a3 3 0 01-3 3H6a3 3 0 01-3-3V7a3 3 0 013-3h4a3 3 0 013 3v1" />
                  </svg>
                </div>
                <div>
                  <h3 class="text-lg font-bold text-gray-900 dark:text-white">Sign Out</h3>
                  <p class="text-sm text-gray-700 dark:text-gray-300 font-medium">Sign out of your account</p>
                </div>
              </div>
              <button
                @click="handleLogoutFromModal"
                class="w-full px-4 sm:px-6 py-3 sm:py-3.5 text-sm font-semibold text-white bg-gradient-to-r from-red-600 to-red-700 hover:from-red-700 hover:to-red-800 rounded-xl transition-all duration-300 shadow-md hover:shadow-lg flex items-center justify-center gap-2"
              >
                <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M17 16l4-4m0 0l-4-4m4 4H7m6 4v1a3 3 0 01-3 3H6a3 3 0 01-3-3V7a3 3 0 013-3h4a3 3 0 013 3v1" />
                </svg>
                Sign Out
              </button>
            </div>
          </div>
        </div>
      </div>
    </div>

    <!-- Folder Creation Modal -->
    <div
      v-if="showFolderModal"
      class="fixed inset-0 bg-black/60 dark:bg-black/80 flex items-center justify-center p-4 z-50 backdrop-blur-md animate-fade-in"
      @click.self="closeFolderModal"
    >
      <div class="bg-white dark:bg-dark-card backdrop-blur-xl rounded-3xl shadow-2xl max-w-md w-full border border-gray-200/50 dark:border-dark-border/50 animate-scale-in">
        <!-- Modal Header -->
        <div class="px-4 sm:px-6 py-4 sm:py-5 border-b border-gray-200/50 dark:border-dark-border/50">
          <div class="flex items-center justify-between">
            <div class="flex items-center gap-3">
              <div class="w-10 h-10 rounded-xl bg-gradient-to-br from-yellow-400 to-amber-500 flex items-center justify-center">
                <svg class="w-5 h-5 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 7v10a2 2 0 002 2h14a2 2 0 002-2V9a2 2 0 00-2-2h-6l-2-2H5a2 2 0 00-2 2z" />
                </svg>
              </div>
              <h2 class="text-xl font-bold text-gray-900 dark:text-white">New Folder</h2>
            </div>
            <button
              @click="closeFolderModal"
              class="p-2 text-gray-500 dark:text-gray-400 hover:text-gray-700 dark:hover:text-gray-200 hover:bg-gray-100 dark:hover:bg-gray-700 rounded-lg transition-all duration-200"
            >
              <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
              </svg>
            </button>
          </div>
        </div>

        <!-- Modal Body -->
        <div class="p-6">
          <div v-if="foldersStore.error" class="mb-4 bg-red-50 dark:bg-red-900/20 border border-red-200 dark:border-red-800 text-red-700 dark:text-red-400 px-4 py-3 rounded-xl text-sm">
            {{ foldersStore.error }}
          </div>

          <div class="space-y-4">
            <div>
              <label for="folderName" class="block text-sm font-semibold text-gray-700 dark:text-gray-300 mb-2">
                Folder Name
              </label>
              <input
                id="folderName"
                v-model="newFolderName"
                type="text"
                placeholder="Enter folder name"
                class="w-full px-4 py-3 bg-gray-50 dark:bg-dark-bg-secondary border border-gray-300 dark:border-dark-border rounded-xl text-gray-900 dark:text-white placeholder-gray-500 dark:placeholder-gray-400 focus:outline-none focus:ring-2 focus:ring-yellow-500 dark:focus:ring-yellow-400 focus:border-transparent transition-all duration-200"
                @keyup.enter="createFolder"
                autofocus
              />
            </div>
          </div>
        </div>

        <!-- Modal Footer -->
        <div class="px-4 sm:px-6 py-4 sm:py-5 border-t border-gray-200/50 dark:border-dark-border/50 flex justify-end gap-3">
          <button
            @click="closeFolderModal"
            class="px-4 py-2.5 text-sm font-semibold text-gray-700 dark:text-gray-300 bg-gray-100 dark:bg-dark-bg-secondary hover:bg-gray-200 dark:hover:bg-dark-hover rounded-xl transition-all duration-200"
          >
            Cancel
          </button>
          <button
            @click="createFolder"
            :disabled="!newFolderName.trim() || foldersStore.isLoading"
            class="px-4 py-2.5 text-sm font-semibold text-white bg-gradient-to-r from-yellow-400 to-amber-500 hover:from-yellow-500 hover:to-amber-600 rounded-xl shadow-lg transition-all duration-200 disabled:opacity-50 disabled:cursor-not-allowed"
          >
            {{ foldersStore.isLoading ? 'Creating...' : 'Create Folder' }}
          </button>
        </div>
      </div>
    </div>

    <!-- Table Configuration Modal -->
    <div
      v-if="showTableModal"
      class="fixed inset-0 bg-black/60 dark:bg-black/80 flex items-center justify-center p-4 z-50 backdrop-blur-md animate-fade-in"
      @click.self="closeTableModal"
    >
      <div class="bg-white dark:bg-dark-card backdrop-blur-xl rounded-3xl shadow-2xl max-w-md w-full border border-gray-200/50 dark:border-dark-border/50 animate-scale-in">
        <!-- Modal Header -->
        <div class="px-4 sm:px-6 py-4 sm:py-5 border-b border-gray-200/50 dark:border-dark-border/50">
          <div class="flex items-center justify-between">
            <div class="flex items-center gap-3">
              <div class="w-10 h-10 rounded-xl bg-gradient-to-br from-yellow-400 to-amber-500 flex items-center justify-center">
                <svg class="w-5 h-5 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M3 10h18M3 14h18m-9-4v8m-7 0h14a2 2 0 002-2V8a2 2 0 00-2-2H5a2 2 0 00-2 2v8a2 2 0 002 2z" />
                </svg>
              </div>
              <h2 class="text-xl font-bold text-gray-900 dark:text-white">Insert Table</h2>
            </div>
            <button
              @click="closeTableModal"
              class="p-2 text-gray-500 dark:text-gray-400 hover:text-gray-700 dark:hover:text-gray-200 hover:bg-gray-100 dark:hover:bg-gray-700 rounded-lg transition-all duration-200"
            >
              <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
              </svg>
            </button>
          </div>
        </div>

        <!-- Modal Body -->
        <div class="p-6">
          <div class="space-y-4">
            <div>
              <label for="tableRows" class="block text-sm font-semibold text-gray-700 dark:text-gray-300 mb-2">
                Number of Rows
              </label>
              <input
                id="tableRows"
                v-model.number="tableRows"
                type="number"
                min="1"
                max="20"
                placeholder="3"
                class="w-full px-4 py-3 bg-gray-50 dark:bg-dark-bg-secondary border border-gray-300 dark:border-dark-border rounded-xl text-gray-900 dark:text-white placeholder-gray-500 dark:placeholder-gray-400 focus:outline-none focus:ring-2 focus:ring-yellow-500 dark:focus:ring-yellow-400 focus:border-transparent transition-all duration-200"
                @keyup.enter="confirmInsertTable"
              />
            </div>

            <div>
              <label for="tableCols" class="block text-sm font-semibold text-gray-700 dark:text-gray-300 mb-2">
                Number of Columns
              </label>
              <input
                id="tableCols"
                v-model.number="tableCols"
                type="number"
                min="1"
                max="10"
                placeholder="3"
                class="w-full px-4 py-3 bg-gray-50 dark:bg-dark-bg-secondary border border-gray-300 dark:border-dark-border rounded-xl text-gray-900 dark:text-white placeholder-gray-500 dark:placeholder-gray-400 focus:outline-none focus:ring-2 focus:ring-yellow-500 dark:focus:ring-yellow-400 focus:border-transparent transition-all duration-200"
                @keyup.enter="confirmInsertTable"
              />
            </div>

            <div class="flex items-center gap-3">
              <input
                id="tableHeader"
                v-model="tableWithHeader"
                type="checkbox"
                class="w-4 h-4 text-yellow-500 bg-gray-100 dark:bg-dark-bg-secondary border-gray-300 dark:border-dark-border rounded focus:ring-yellow-500 dark:focus:ring-yellow-400 focus:ring-2"
              />
              <label for="tableHeader" class="text-sm font-semibold text-gray-700 dark:text-gray-300 cursor-pointer">
                Include Header Row
              </label>
            </div>
          </div>
        </div>

        <!-- Modal Footer -->
        <div class="px-4 sm:px-6 py-4 sm:py-5 border-t border-gray-200/50 dark:border-dark-border/50 flex justify-end gap-3">
          <button
            @click="closeTableModal"
            class="px-4 py-2.5 text-sm font-semibold text-gray-700 dark:text-gray-300 bg-gray-100 dark:bg-dark-bg-secondary hover:bg-gray-200 dark:hover:bg-dark-hover rounded-xl transition-all duration-200"
          >
            Cancel
          </button>
          <button
            @click="confirmInsertTable"
            class="px-4 py-2.5 text-sm font-semibold text-white bg-gradient-to-r from-yellow-400 to-amber-500 hover:from-yellow-500 hover:to-amber-600 rounded-xl shadow-lg transition-all duration-200"
          >
            Insert Table
          </button>
        </div>
      </div>
    </div>

    <!-- Context Menu for Folders -->
    <div
      v-if="showContextMenu"
      class="context-menu fixed z-50 bg-white dark:bg-dark-card border border-gray-200 dark:border-dark-border rounded-xl shadow-2xl py-2 min-w-[180px] animate-scale-in"
      :style="{ left: contextMenuPosition.x + 'px', top: contextMenuPosition.y + 'px' }"
      @click.stop
    >
      <button
        @click="handleRenameFolder"
        class="w-full px-4 py-2.5 text-left text-sm text-gray-700 dark:text-gray-300 hover:bg-gray-100 dark:hover:bg-dark-hover transition-colors flex items-center gap-3"
      >
        <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z" />
        </svg>
        <span>Rename Folder</span>
      </button>
      <button
        @click="handleDeleteFolder"
        class="w-full px-4 py-2.5 text-left text-sm text-red-600 dark:text-red-400 hover:bg-red-50 dark:hover:bg-red-900/20 transition-colors flex items-center gap-3"
      >
        <svg class="w-4 h-4" fill="none" stroke="currentColor" viewBox="0 0 24 24">
          <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
        </svg>
        <span>Delete Folder</span>
      </button>
    </div>

    <!-- Rename Folder Modal -->
    <div
      v-if="showRenameFolderModal"
      class="fixed inset-0 bg-black/60 dark:bg-black/80 flex items-center justify-center p-4 z-50 backdrop-blur-md animate-fade-in"
      @click.self="closeRenameFolderModal"
    >
      <div class="bg-white dark:bg-dark-card backdrop-blur-xl rounded-3xl shadow-2xl max-w-md w-full border border-gray-200/50 dark:border-dark-border/50 animate-scale-in">
        <!-- Modal Header -->
        <div class="px-4 sm:px-6 py-4 sm:py-5 border-b border-gray-200/50 dark:border-dark-border/50">
          <div class="flex items-center justify-between">
            <div class="flex items-center gap-3">
              <div class="w-10 h-10 rounded-xl bg-gradient-to-br from-yellow-400 to-amber-500 flex items-center justify-center">
                <svg class="w-5 h-5 text-white" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M11 5H6a2 2 0 00-2 2v11a2 2 0 002 2h11a2 2 0 002-2v-5m-1.414-9.414a2 2 0 112.828 2.828L11.828 15H9v-2.828l8.586-8.586z" />
                </svg>
              </div>
              <h2 class="text-xl font-bold text-gray-900 dark:text-white">Rename Folder</h2>
            </div>
            <button
              @click="closeRenameFolderModal"
              class="p-2 text-gray-500 dark:text-gray-400 hover:text-gray-700 dark:hover:text-gray-200 hover:bg-gray-100 dark:hover:bg-gray-700 rounded-lg transition-all duration-200"
            >
              <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
              </svg>
            </button>
          </div>
        </div>

        <!-- Modal Body -->
        <div class="p-6">
          <div v-if="foldersStore.error" class="mb-4 bg-red-50 dark:bg-red-900/20 border border-red-200 dark:border-red-800 text-red-700 dark:text-red-400 px-4 py-3 rounded-xl text-sm">
            {{ foldersStore.error }}
          </div>

          <div class="space-y-4">
            <div>
              <label for="renameFolderName" class="block text-sm font-semibold text-gray-700 dark:text-gray-300 mb-2">
                Folder Name
              </label>
              <input
                id="renameFolderName"
                v-model="renameFolderName"
                type="text"
                placeholder="Enter folder name"
                class="w-full px-4 py-3 bg-gray-50 dark:bg-dark-bg-secondary border border-gray-300 dark:border-dark-border rounded-xl text-gray-900 dark:text-white placeholder-gray-500 dark:placeholder-gray-400 focus:outline-none focus:ring-2 focus:ring-yellow-500 dark:focus:ring-yellow-400 focus:border-transparent transition-all duration-200"
                @keyup.enter="renameFolder"
                autofocus
              />
            </div>
          </div>
        </div>

        <!-- Modal Footer -->
        <div class="px-4 sm:px-6 py-4 sm:py-5 border-t border-gray-200/50 dark:border-dark-border/50 flex justify-end gap-3">
          <button
            @click="closeRenameFolderModal"
            class="px-4 py-2.5 text-sm font-semibold text-gray-700 dark:text-gray-300 bg-gray-100 dark:bg-dark-bg-secondary hover:bg-gray-200 dark:hover:bg-dark-hover rounded-xl transition-all duration-200"
          >
            Cancel
          </button>
          <button
            @click="renameFolder"
            :disabled="!renameFolderName.trim() || foldersStore.isLoading"
            class="px-4 py-2.5 text-sm font-semibold text-white bg-gradient-to-r from-yellow-400 to-amber-500 hover:from-yellow-500 hover:to-amber-600 rounded-xl shadow-lg transition-all duration-200 disabled:opacity-50 disabled:cursor-not-allowed"
          >
            {{ foldersStore.isLoading ? 'Renaming...' : 'Rename' }}
          </button>
        </div>
      </div>
    </div>

    <!-- Delete Folder Confirmation Modal -->
    <div
      v-if="showDeleteFolderModal"
      class="fixed inset-0 bg-black/60 dark:bg-black/80 flex items-center justify-center p-4 z-50 backdrop-blur-md animate-fade-in"
      @click.self="closeDeleteFolderModal"
    >
      <div class="bg-white dark:bg-dark-card backdrop-blur-xl rounded-3xl shadow-2xl max-w-md w-full border border-gray-200/50 dark:border-dark-border/50 animate-scale-in">
        <!-- Modal Header -->
        <div class="px-4 sm:px-6 py-4 sm:py-5 border-b border-gray-200/50 dark:border-dark-border/50">
          <div class="flex items-center justify-between">
            <div class="flex items-center gap-3">
              <div class="w-10 h-10 rounded-xl bg-red-100 dark:bg-red-900/30 flex items-center justify-center">
                <svg class="w-5 h-5 text-red-600 dark:text-red-400" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                  <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M19 7l-.867 12.142A2 2 0 0116.138 21H7.862a2 2 0 01-1.995-1.858L5 7m5 4v6m4-6v6m1-10V4a1 1 0 00-1-1h-4a1 1 0 00-1 1v3M4 7h16" />
                </svg>
              </div>
              <h2 class="text-xl font-bold text-gray-900 dark:text-white">Delete Folder</h2>
            </div>
            <button
              @click="closeDeleteFolderModal"
              class="p-2 text-gray-500 dark:text-gray-400 hover:text-gray-700 dark:hover:text-gray-200 hover:bg-gray-100 dark:hover:bg-gray-700 rounded-lg transition-all duration-200"
            >
              <svg class="w-5 h-5" fill="none" stroke="currentColor" viewBox="0 0 24 24">
                <path stroke-linecap="round" stroke-linejoin="round" stroke-width="2" d="M6 18L18 6M6 6l12 12" />
              </svg>
            </button>
          </div>
        </div>

        <!-- Modal Body -->
        <div class="p-6">
          <div v-if="foldersStore.error" class="mb-4 bg-red-50 dark:bg-red-900/20 border border-red-200 dark:border-red-800 text-red-700 dark:text-red-400 px-4 py-3 rounded-xl text-sm">
            {{ foldersStore.error }}
          </div>

          <div class="space-y-4">
            <p class="text-gray-700 dark:text-gray-300">
              Are you sure you want to delete this folder? Notes in this folder will be moved to "All Notes" and will not be deleted.
            </p>
            <div v-if="deletingFolderId" class="bg-gray-50 dark:bg-dark-bg-secondary rounded-xl p-4">
              <p class="text-sm text-gray-600 dark:text-gray-400">
                <span class="font-semibold">Folder:</span> {{ foldersStore.folders.find(f => f.id === deletingFolderId)?.name }}
              </p>
              <p class="text-sm text-gray-600 dark:text-gray-400 mt-1">
                <span class="font-semibold">Notes in folder:</span> {{ getNotesInFolder(deletingFolderId).length }}
              </p>
            </div>
          </div>
        </div>

        <!-- Modal Footer -->
        <div class="px-4 sm:px-6 py-4 sm:py-5 border-t border-gray-200/50 dark:border-dark-border/50 flex justify-end gap-3">
          <button
            @click="closeDeleteFolderModal"
            class="px-4 py-2.5 text-sm font-semibold text-gray-700 dark:text-gray-300 bg-gray-100 dark:bg-dark-bg-secondary hover:bg-gray-200 dark:hover:bg-dark-hover rounded-xl transition-all duration-200"
          >
            Cancel
          </button>
          <button
            @click="deleteFolder"
            :disabled="foldersStore.isLoading"
            class="px-4 py-2.5 text-sm font-semibold text-white bg-red-600 hover:bg-red-700 rounded-xl shadow-lg transition-all duration-200 disabled:opacity-50 disabled:cursor-not-allowed"
          >
            {{ foldersStore.isLoading ? 'Deleting...' : 'Delete Folder' }}
          </button>
        </div>
      </div>
    </div>

  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted, watch, onUnmounted, nextTick } from 'vue'
import { useRouter } from 'vue-router'
import { useDebounceFn } from '@vueuse/core'
import { useAuthStore } from '@/stores/auth'
import { useNotesStore } from '@/stores/notes'
import { useFoldersStore } from '@/stores/folders'
import type { Note, CreateNoteDto } from '@/types'
import { useEditor, EditorContent } from '@tiptap/vue-3'
import StarterKit from '@tiptap/starter-kit'
import Image from '@tiptap/extension-image'
import TaskList from '@tiptap/extension-task-list'
import TaskItem from '@tiptap/extension-task-item'
import Underline from '@tiptap/extension-underline'
import Highlight from '@tiptap/extension-highlight'
import { TextStyle } from '@tiptap/extension-text-style'
import { Color } from '@tiptap/extension-color'
import { Table } from '@tiptap/extension-table'
import { TableRow } from '@tiptap/extension-table-row'
import { TableHeader } from '@tiptap/extension-table-header'
import { TableCell } from '@tiptap/extension-table-cell'

const router = useRouter()
const authStore = useAuthStore()
const notesStore = useNotesStore()
const foldersStore = useFoldersStore()

const showModal = ref(false)
const showDeleteModal = ref(false)
const showUserModal = ref(false)
const showFolderModal = ref(false)
const selectedFolderId = ref<string | null>(null)
const newFolderName = ref('')
const showRenameFolderModal = ref(false)
const renamingFolderId = ref<string | null>(null)
const renameFolderName = ref('')
const showContextMenu = ref(false)
const contextMenuPosition = ref({ x: 0, y: 0 })
const contextMenuFolderId = ref<string | null>(null)
const showDeleteFolderModal = ref(false)
const deletingFolderId = ref<string | null>(null)
const showTableModal = ref(false)
const tableRows = ref(3)
const tableCols = ref(3)
const tableWithHeader = ref(true)
const activeTab = ref<'profile' | 'security'>('profile')
const successMessage = ref('')
const titleErrorMessage = ref('')
const isEditing = ref(false)
const editingNoteId = ref<string | null>(null)
const deleteNoteId = ref<string | null>(null)
const fileInput = ref<HTMLInputElement | null>(null)
const imageInput = ref<HTMLInputElement | null>(null)
const titleError = ref(false)
const isSaving = ref(false)
const lastSaved = ref<Date | null>(null)
const autoSaveTimer = ref<ReturnType<typeof setTimeout> | null>(null)
const showHighlightDropdown = ref(false)
const highlightDropdownRef = ref<HTMLElement | null>(null)
const highlightDropdownPosition = ref({ top: 0, left: 0 })

// Track which editor is currently active
const activeEditorRef = ref<'title' | 'content'>('content')

const noteForm = ref<CreateNoteDto>({
  title: '',
  description: '',
  content: ''
})

// TipTap Editor Setup
const editor = useEditor({
      extensions: [
    StarterKit.configure({
      heading: {
        levels: [1, 2, 3],
      },
        }),
        Image.configure({
          inline: true,
          allowBase64: true,
        }),
        TaskList,
        TaskItem.configure({
          nested: true,
        }),
    Underline,
    Highlight.configure({
      multicolor: true,
    }),
    TextStyle,
    Color,
        Table.configure({
          resizable: true,
        }),
        TableRow,
        TableHeader,
        TableCell,
      ],
  content: '',
      editorProps: {
        attributes: {
      class: 'prose prose-sm sm:prose lg:prose-lg xl:prose-2xl mx-auto focus:outline-none min-h-[300px] p-4 text-gray-900 dark:text-gray-100',
      'data-placeholder': 'Write your note content here...',
        },
      },
      onUpdate: ({ editor }) => {
        noteForm.value.content = editor.getHTML()
        triggerAutoSave()
        // Maintain dash-list class when in dash mode
        nextTick(() => {
          const editorElement = editor.view.dom as HTMLElement
          if (editorElement && isDashListMode.value) {
            const bulletLists = editorElement.querySelectorAll('ul:not([data-type="taskList"])')
            bulletLists.forEach((ul) => {
              const ulElement = ul as HTMLElement
              if (!ulElement.classList.contains('dash-list')) {
                ulElement.classList.add('dash-list')
                // Also set inline styles as fallback to ensure bullets are hidden
                ulElement.style.listStyle = 'none'
                ulElement.style.listStyleType = 'none'
                // Also apply styles to list items
                const listItems = ulElement.querySelectorAll('li')
                listItems.forEach((li) => {
                  const liElement = li as HTMLElement
                  liElement.style.listStyle = 'none'
                  liElement.style.listStyleType = 'none'
                })
              }
            })
          }
        })
      },
  onFocus: () => {
    activeEditorRef.value = 'content'
  },
})

// Title Editor Setup (for formatting title)
const titleEditor = useEditor({
  extensions: [
    StarterKit.configure({
      heading: false,
      blockquote: false,
      codeBlock: false,
      horizontalRule: false,
      dropcursor: false,
      gapcursor: false,
    }),
    Underline,
    Highlight.configure({
      multicolor: true,
    }),
    TextStyle,
    Color,
    TaskList,
    TaskItem.configure({
      nested: true,
    }),
  ],
  content: '',
  editorProps: {
    attributes: {
      class: 'text-xl font-medium focus:outline-none text-white',
      'data-placeholder': 'Title',
    },
  },
  onUpdate: ({ editor }) => {
    noteForm.value.title = editor.getHTML()
    // Clear error when user starts typing
    const titleText = extractTextFromHtml(editor.getHTML()).trim()
    if (titleText && titleError.value) {
      titleError.value = false
      titleErrorMessage.value = ''
    }
  triggerAutoSave()
  },
  onFocus: () => {
    activeEditorRef.value = 'title'
  },
})

// Helper function to extract text from HTML
const extractTextFromHtml = (html: string): string => {
  if (!html) return ''
  const tmp = document.createElement('div')
  tmp.innerHTML = html
  return tmp.textContent || tmp.innerText || ''
}

// Sync title editor when noteForm.title changes externally
watch(() => noteForm.value.title, (newTitle) => {
  if (titleEditor.value && titleEditor.value.getHTML() !== newTitle) {
    // Check if it's HTML or plain text
    if (newTitle && !newTitle.startsWith('<')) {
      // Plain text, convert to HTML
      titleEditor.value.commands.setContent(`<p>${newTitle}</p>`)
  } else {
      titleEditor.value.commands.setContent(newTitle || '')
    }
  }
})

// Sync editor content when noteForm.content changes externally
watch(() => noteForm.value.content, (newContent) => {
  if (editor.value && editor.value.getHTML() !== newContent) {
    editor.value.commands.setContent(newContent || '')
  }
})

// Helper function to get the active editor (title or content)
const getActiveEditor = () => {
  // Check if title editor is focused (most reliable check)
  if (titleEditor.value?.isFocused) {
    activeEditorRef.value = 'title'
    return titleEditor.value
  }
  // Check if content editor is focused (most reliable check)
  if (editor.value?.isFocused) {
    activeEditorRef.value = 'content'
    return editor.value
  }
  
  // Check if title editor's DOM element has focus (fallback for edge cases)
  if (titleEditor.value) {
    const titleElement = titleEditor.value.view.dom as HTMLElement
    if (titleElement && document.activeElement && titleElement.contains(document.activeElement)) {
      activeEditorRef.value = 'title'
      return titleEditor.value
    }
  }
  
  // Check if content editor's DOM element has focus (fallback for edge cases)
  if (editor.value) {
    const contentElement = editor.value.view.dom as HTMLElement
    if (contentElement && document.activeElement && contentElement.contains(document.activeElement)) {
      activeEditorRef.value = 'content'
      return editor.value
    }
  }
  
  // Fallback: use the last known active editor if it exists
  if (activeEditorRef.value === 'title' && titleEditor.value) {
    return titleEditor.value
  }
  // Default to content editor (most commonly used)
  return editor.value
}

// Helper function to ensure editor is focused before applying command
const applyToActiveEditor = (command: (editor: any) => void) => {
  const activeEditor = getActiveEditor()
  if (activeEditor) {
    // Focus the editor if not already focused
    if (!activeEditor.isFocused) {
      activeEditor.commands.focus()
    }
    // Apply the command
    command(activeEditor)
  }
}

// Watch for modal opening to ensure editor is ready
watch(showModal, async (isOpen) => {
  if (isOpen && editor.value) {
    await nextTick()
    // Focus editor after modal opens
    setTimeout(() => {
      editor.value?.commands.focus()
    }, 100)
  }
})

// Auto-save function
const performAutoSave = async () => {
  // Don't save if modal is closed or no title
  if (!showModal.value) {
    return
  }

  // Check if title has actual text content
  const titleText = extractTextFromHtml(noteForm.value.title).trim()
  if (!titleText) {
    return // Don't save notes without a title
  }

  // Prevent concurrent saves
  if (isSaving.value) {
    return
  }


  isSaving.value = true

  try {
    // Get the latest HTML directly from editors
    const titleHtml = titleEditor.value?.getHTML() || noteForm.value.title || ''
    const contentHtml = editor.value?.getHTML() || noteForm.value.content || ''
    
    // Create updated note form with latest editor content
    const updatedNoteForm = {
      ...noteForm.value,
      title: titleHtml,
      content: contentHtml
    }
    
    if (isEditing.value && editingNoteId.value) {
      // Update existing note
      await notesStore.updateNote(editingNoteId.value, updatedNoteForm)
    } else {
      // Create new note if it doesn't exist yet
      if (!editingNoteId.value) {
        const newNote = await notesStore.createNote(updatedNoteForm)
        if (newNote) {
          // Set the note ID so future saves will update instead of create
          editingNoteId.value = newNote.id
          isEditing.value = true
          // Ensure we're viewing the notes list
          if (currentView.value === 'deleted') {
            currentView.value = 'all'
          }
          // Clear search query so the new note is visible
          searchQuery.value = ''
        }
      } else {
        // Update the note we just created
        await notesStore.updateNote(editingNoteId.value, updatedNoteForm)
      }
    }

    if (!notesStore.error) {
      lastSaved.value = new Date()
    }
  } catch (error) {
    console.error('Auto-save error:', error)
  } finally {
    isSaving.value = false
  }
}

// Debounced auto-save (1.5 seconds delay)
const debouncedAutoSave = useDebounceFn(performAutoSave, 1500)

const triggerAutoSave = () => {
  // Clear any existing timer
  if (autoSaveTimer.value) {
    clearTimeout(autoSaveTimer.value)
  }
  // Trigger debounced save
  debouncedAutoSave()
}

const profileForm = ref({
  name: '',
  email: ''
})

const passwordForm = ref({
  currentPassword: '',
  newPassword: ''
})

const showCurrentPassword = ref(false)
const showNewPassword = ref(false)

const searchQuery = ref('')
const sortField = ref<'createdAt' | 'updatedAt' | 'title'>('updatedAt')
const sortOrder = ref<'asc' | 'desc'>('desc')
const currentView = ref<'all' | 'deleted' | 'folder'>('all')
const sidebarVisible = ref(true)

// Flexible navigation state - toggles between forward and backward
const navigationDirection = ref<'forward' | 'back'>('forward')

// Handle navigation - toggles sidebar and switches direction
const handleNavigation = () => {
  // Toggle sidebar to show it
  toggleSidebar()
  // Switch direction for next click
  navigationDirection.value = navigationDirection.value === 'forward' ? 'back' : 'forward'
}

watch([searchQuery, sortField, sortOrder], () => {
  notesStore.setFilter({
    searchQuery: searchQuery.value,
    sortField: sortField.value,
    sortOrder: sortOrder.value
  })
})

watch(currentView, async (newView) => {
  if (newView === 'deleted') {
    await notesStore.fetchNotes(true)
  } else {
    await notesStore.fetchNotes(false)
  }
})


onMounted(async () => {
  // Ensure authentication is restored before fetching data
  const authStore = useAuthStore()
  if (authStore.token && !authStore.user) {
    await authStore.fetchCurrentUser()
  }
  
  // Only fetch notes if authenticated
  if (authStore.isAuthenticated) {
    await notesStore.fetchNotes()
    await foldersStore.fetchFolders()
  } else {
    // If not authenticated, redirect will happen via router guard
    console.warn('User not authenticated, skipping data fetch')
  }
  
  // Close context menu and highlight dropdown when clicking outside
  const handleClickOutside = (event: MouseEvent) => {
    const target = event.target as HTMLElement
    // Close context menu when clicking outside
    if (showContextMenu.value && !target.closest('.context-menu')) {
      closeContextMenu()
    }
    // Close highlight dropdown when clicking outside
    if (showHighlightDropdown.value) {
      // Check if click is outside both the button and the dropdown
      const isOutsideButton = highlightDropdownRef.value && !highlightDropdownRef.value.contains(target)
      const isOutsideDropdown = !target.closest('[data-highlight-dropdown]')
      if (isOutsideButton && isOutsideDropdown) {
        showHighlightDropdown.value = false
      }
    }
  }
  document.addEventListener('click', handleClickOutside)
})

onUnmounted(() => {
  // Clean up auto-save timer
  if (autoSaveTimer.value) {
    clearTimeout(autoSaveTimer.value)
  }
  // Destroy editors
  if (editor.value) {
    editor.value.destroy()
  }
  if (titleEditor.value) {
    titleEditor.value.destroy()
  }
})

const handleLogout = async () => {
  await authStore.logout()
  router.push('/login')
}

const handleLogoutFromModal = async () => {
  closeUserModal()
  await handleLogout()
}

const getUserInitials = (): string => {
  const name = authStore.user?.name || 'User'
  const parts = name.split(' ')
  if (parts.length >= 2) {
    return (parts[0][0] + parts[parts.length - 1][0]).toUpperCase()
  }
  return name.substring(0, 2).toUpperCase()
}

const handleImageError = (event: Event) => {
  // If image fails to load, clear the profileImageUrl so it falls back to initials
  const target = event.target as HTMLImageElement
  if (target && authStore.user) {
    // Remove the broken image URL
    authStore.user.profileImageUrl = undefined
    // Hide the image element
    target.style.display = 'none'
  }
}

const openCreateModal = () => {
  console.log('Opening create modal')
  isEditing.value = false
  editingNoteId.value = null
  noteForm.value = { 
    title: '', 
    description: '', 
    content: '',
    folderId: selectedFolderId.value || undefined
  }
  titleError.value = false
  titleErrorMessage.value = ''
  isSaving.value = false
  lastSaved.value = null
  
  // Clear editor content
  nextTick(() => {
    if (editor.value) {
      editor.value.commands.setContent('')
    }
    if (titleEditor.value) {
      titleEditor.value.commands.setContent('')
    }
  })
  
  // Show modal
  showModal.value = true
}

const handleNoteClick = (note: Note) => {
  // Don't open edit modal for deleted notes
  if (currentView.value === 'deleted') {
    return
  }
  
  // If modal is already open, close it first
  if (showModal.value) {
    closeModal()
    // Wait for modal to close before opening edit
    setTimeout(() => {
      openEditModal(note)
    }, 150)
  } else {
    openEditModal(note)
  }
}

const openEditModal = (note: Note) => {
  console.log('Opening edit modal for note:', note)
  isEditing.value = true
  editingNoteId.value = note.id
  noteForm.value = {
    title: note.title,
    description: note.description || '',
    content: note.content || '',
    folderId: note.folderId
  }
  titleError.value = false
  titleErrorMessage.value = ''
  isSaving.value = false
  lastSaved.value = null
  
  // Set editor content
  nextTick(() => {
    if (editor.value) {
      editor.value.commands.setContent(note.content || '')
    }
    if (titleEditor.value) {
      // Check if title is HTML or plain text
      const titleContent = note.title || ''
      if (titleContent && !titleContent.startsWith('<')) {
        // Plain text, convert to HTML
        titleEditor.value.commands.setContent(`<p>${titleContent}</p>`)
      } else {
        titleEditor.value.commands.setContent(titleContent)
      }
    }
  })
  
  // Show modal
  showModal.value = true
}

const closeModal = async () => {
  // Don't close if currently saving
  if (isSaving.value) {
    return
  }
  
  // Validate title is required before closing
  const titleText = extractTextFromHtml(noteForm.value.title).trim()
  if (!titleText) {
    titleError.value = true
    // Show custom notification
    showTitleError('Title is required. Please enter a title before closing.')
    // Focus on title editor to show the error
    nextTick(() => {
      titleEditor.value?.commands.focus()
    })
    return
  }
  
  // Cancel any pending auto-save to prevent conflicts
  if (autoSaveTimer.value) {
    clearTimeout(autoSaveTimer.value)
    autoSaveTimer.value = null
  }
  
  // Perform a final save before closing
  if (showModal.value) {
    try {
      isSaving.value = true
      
      // Get the latest HTML directly from editors
      const titleHtml = titleEditor.value?.getHTML() || noteForm.value.title || ''
      const contentHtml = editor.value?.getHTML() || noteForm.value.content || ''
      
      // Create updated note form with latest editor content
      const updatedNoteForm = {
        ...noteForm.value,
        title: titleHtml,
        content: contentHtml
      }
      
      // Wait for save to complete before closing
      if (isEditing.value && editingNoteId.value) {
        // Update existing note
        await notesStore.updateNote(editingNoteId.value, updatedNoteForm)
      } else if (!editingNoteId.value) {
        // Create note if it doesn't exist yet (title is already validated above)
        const newNote = await notesStore.createNote(updatedNoteForm)
        if (newNote) {
          editingNoteId.value = newNote.id
          isEditing.value = true
          // Ensure we're viewing the notes list
          if (currentView.value === 'deleted') {
            currentView.value = 'all'
          }
          // Clear search query so the new note is visible
          searchQuery.value = ''
        }
      }
      
      // Only update lastSaved if there was no error
      if (!notesStore.error) {
        lastSaved.value = new Date()
      }
    } catch (error) {
      console.error('Error saving on close:', error)
      // Continue closing even if save fails
    } finally {
      isSaving.value = false
    }
  }
  
  // Close the modal after save completes
  showModal.value = false
  noteForm.value = { title: '', description: '', content: '', folderId: undefined }
  isEditing.value = false
  editingNoteId.value = null
  titleError.value = false
  titleErrorMessage.value = ''
  isSaving.value = false
  lastSaved.value = null
  
  // Clear editor content
  if (editor.value) {
    editor.value.commands.setContent('')
  }
  if (titleEditor.value) {
    titleEditor.value.commands.setContent('')
  }
}

const handleFormKeydown = (event: KeyboardEvent) => {
  // Don't prevent Enter in table cells or editor - let TipTap handle it
  const target = event.target as HTMLElement
  const editorElement = editor.value?.view.dom as HTMLElement
  const titleEditorElement = titleEditor.value?.view.dom as HTMLElement
  
  // Check if the event target is inside a table, editor, or title editor
  if (target.closest('table') || 
      (editorElement && editorElement.contains(target)) ||
      (titleEditorElement && titleEditorElement.contains(target))) {
    // TipTap will handle Enter key in table cells and editors
    return
  }
  // For other form elements (like inputs outside editors), prevent form submission on Enter
  // Only allow form submission via explicit handleSubmit calls
  if (event.key === 'Enter' && !event.shiftKey) {
    event.preventDefault()
  }
}

const handleSubmit = async () => {
  
  // Check if title is required - extract text from HTML
  const titleText = extractTextFromHtml(noteForm.value.title).trim()
  if (!titleText) {
    titleError.value = true
    // Show custom notification
    showTitleError('Title is required. Please enter a title before saving.')
    // Focus on title editor to show the error
    nextTick(() => {
      titleEditor.value?.commands.focus()
    })
    return
  }

  titleError.value = false
  
  // Trigger immediate save before closing
  try {
    await performAutoSave()
  } catch (error) {
    console.error('Error during final save:', error)
    // Continue closing even if save fails
  }
  
  // Close modal
  closeModal()
}

const confirmDelete = (id: string) => {
  deleteNoteId.value = id
  showDeleteModal.value = true
}

const closeDeleteModal = () => {
  showDeleteModal.value = false
  deleteNoteId.value = null
}

const handleDelete = async () => {
  if (deleteNoteId.value) {
    const success = await notesStore.deleteNote(deleteNoteId.value)
    if (success) {
      closeDeleteModal()
    }
  }
}

const restoreNote = async (id: string) => {
  const success = await notesStore.restoreNote(id)
  if (success) {
    // Refresh both lists
    if (currentView.value === 'deleted') {
      await notesStore.fetchNotes(true)
    } else {
      await notesStore.fetchNotes(false)
    }
  }
}

const confirmPermanentDelete = (id: string) => {
  deleteNoteId.value = id
  showDeleteModal.value = true
}

const handlePermanentDelete = async () => {
  if (deleteNoteId.value) {
    const success = await notesStore.permanentDeleteNote(deleteNoteId.value)
    if (success) {
      closeDeleteModal()
      // Refresh deleted notes list
      await notesStore.fetchNotes(true)
    }
  }
}

const openUserModal = () => {
  console.log('Opening user modal...', { user: authStore.user })
  if (authStore.user) {
    profileForm.value = {
      name: authStore.user.name,
      email: authStore.user.email
    }
  }
  passwordForm.value = {
    currentPassword: '',
    newPassword: ''
  }
  showCurrentPassword.value = false
  showNewPassword.value = false
  activeTab.value = 'profile'
  successMessage.value = ''
  authStore.clearError()
  showUserModal.value = true
  console.log('showUserModal set to:', showUserModal.value)
}

const closeUserModal = () => {
  showUserModal.value = false
  profileForm.value = { name: '', email: '' }
  passwordForm.value = { currentPassword: '', newPassword: '' }
  showCurrentPassword.value = false
  showNewPassword.value = false
  successMessage.value = ''
  authStore.clearError()
}

const showSuccess = (message: string) => {
  successMessage.value = message
  setTimeout(() => {
    successMessage.value = ''
  }, 5000)
}

const showTitleError = (message: string) => {
  titleErrorMessage.value = message
  setTimeout(() => {
    titleErrorMessage.value = ''
  }, 5000)
}

const handleUpdateProfile = async () => {
  const success = await authStore.updateProfile(profileForm.value)
  if (success) {
    showSuccess('Profile updated successfully!')
  }
}

const handleChangePassword = async () => {
  const success = await authStore.changePassword(passwordForm.value)
  if (success) {
    showSuccess('Password changed successfully!')
    passwordForm.value = {
      currentPassword: '',
      newPassword: ''
    }
    showCurrentPassword.value = false
    showNewPassword.value = false
  }
}

// Editor Toolbar Handlers
const toggleHighlightDropdown = () => {
  showHighlightDropdown.value = !showHighlightDropdown.value
  if (showHighlightDropdown.value) {
    nextTick(() => {
      // Update position when dropdown opens
      highlightDropdownPosition.value = getHighlightDropdownStyle()
    })
  }
}

const getHighlightDropdownStyle = () => {
  if (!highlightDropdownRef.value) {
    return { top: 0, left: 0 }
  }
  
  const rect = highlightDropdownRef.value.getBoundingClientRect()
  return {
    top: rect.bottom + 4,
    left: rect.left
  }
}

const applyHighlightColor = (color: string) => {
  const activeEditor = getActiveEditor()
  if (!activeEditor) return
  
  // Map color names to CSS color values
  const colorMap: Record<string, string> = {
    purple: '#a855f7',
    pink: '#ec4899',
    orange: '#f97316',
    mint: '#34d399',
    blue: '#3b82f6',
  }
  
  const colorValue = colorMap[color] || '#fef08a' // default yellow
  
  // Apply text color (instead of background highlight)
  activeEditor.chain().focus().setColor(colorValue).run()
  
  // Close dropdown
  showHighlightDropdown.value = false
}

const handleAttachImage = () => {
  imageInput.value?.click()
}

const handleImageUpload = async (event: Event) => {
  const target = event.target as HTMLInputElement
  const file = target.files?.[0]
  if (file && editor.value) {
    // Check file size (max 5MB)
    if (file.size > 5 * 1024 * 1024) {
      alert('Image size must be less than 5MB')
      target.value = ''
      return
    }

    // Check file type
    if (!file.type.startsWith('image/')) {
      alert('Please select an image file')
      target.value = ''
      return
    }

    // Convert to base64 for embedding
    const reader = new FileReader()
    reader.onload = (e) => {
      const result = e.target?.result as string
      if (result && editor.value) {
        editor.value.chain().focus().setImage({ src: result }).run()
      }
    }
    reader.readAsDataURL(file)
    target.value = ''
  }
}

const handleInsertTable = () => {
  // Open table configuration modal
  showTableModal.value = true
}

const closeTableModal = () => {
  showTableModal.value = false
  // Reset to defaults
  tableRows.value = 3
  tableCols.value = 3
  tableWithHeader.value = true
}

const confirmInsertTable = async () => {
  // Only insert table in content editor, not title editor
  if (!editor.value) {
    console.error('Editor is not available')
    return
  }
  
  // Validate inputs
  const rows = Math.max(1, Math.min(20, parseInt(String(tableRows.value)) || 3))
  const cols = Math.max(1, Math.min(10, parseInt(String(tableCols.value)) || 3))
  
  // Focus the editor first
  editor.value.commands.focus()
  
  // Wait for next tick to ensure editor is ready and focused
  await nextTick()
  if (!editor.value) return
  
  // Try to insert table using chain API
  try {
    editor.value.chain().focus().insertTable({ 
      rows: rows, 
      cols: cols, 
      withHeaderRow: tableWithHeader.value 
    }).run()
    
    // Wait for the editor to update and render the table
    await nextTick()
    
    // Check if table was actually inserted by checking HTML
    const html = editor.value.getHTML()
    if (html.includes('<table')) {
      console.log('✓ Table inserted successfully')
      // Manually update the content to ensure it includes the table
      noteForm.value.content = html
      // Trigger auto-save to persist the table
      triggerAutoSave()
      // Close modal
      closeTableModal()
    } else {
      console.warn('⚠ insertTable command executed but table not found in HTML')
      // Fallback: try commands API
      if (editor.value.commands.insertTable) {
        editor.value.commands.insertTable({ 
          rows: rows, 
          cols: cols, 
          withHeaderRow: tableWithHeader.value 
        })
        // Wait again for the fallback insertion
        await nextTick()
        const fallbackHtml = editor.value.getHTML()
        if (fallbackHtml.includes('<table')) {
          noteForm.value.content = fallbackHtml
          triggerAutoSave()
          closeTableModal()
        }
      }
    }
  } catch (error) {
    console.error('Error inserting table:', error)
    // Fallback: try commands API directly
    try {
      if (editor.value.commands.insertTable) {
        editor.value.commands.insertTable({ 
          rows: rows, 
          cols: cols, 
          withHeaderRow: tableWithHeader.value 
        })
        // Wait for the fallback insertion
        await nextTick()
        const fallbackHtml = editor.value.getHTML()
        if (fallbackHtml.includes('<table')) {
          noteForm.value.content = fallbackHtml
          triggerAutoSave()
          closeTableModal()
        }
      }
    } catch (fallbackError) {
      console.error('Fallback insertTable also failed:', fallbackError)
    }
  }
}

const handleAttachFile = () => {
  fileInput.value?.click()
}

const handleFileUpload = async (event: Event) => {
  const target = event.target as HTMLInputElement
  const file = target.files?.[0]
  if (file && editor.value) {
    // Check file size (max 10MB)
    if (file.size > 10 * 1024 * 1024) {
      alert('File size must be less than 10MB')
      target.value = ''
      return
    }

    // For now, we'll add the file as a link in the editor
    // In a real app, you'd upload to a server and get a URL
    const fileName = file.name
    const fileSize = (file.size / 1024).toFixed(2) + ' KB'
    
    // Create a download link (using data URL for small files, or you'd use a server URL)
    const reader = new FileReader()
    reader.onload = (e) => {
      const result = e.target?.result as string
      if (result && editor.value) {
        // Insert file reference as a link
        editor.value.chain().focus().insertContent(
          `<p><a href="${result}" download="${fileName}" class="file-attachment">📎 ${fileName} (${fileSize})</a></p>`
        ).run()
      }
    }
    reader.readAsDataURL(file)
    target.value = ''
  }
}

// Track if we're in dash list mode
const isDashListMode = ref(false)

const handleToggleDashList = () => {
  // Always use content editor for dash lists (dash lists don't work in title)
  if (!editor.value) {
    return
  }
  
  // Ensure content editor is focused
  if (!editor.value.isFocused) {
    editor.value.commands.focus()
  }
  
  if (editor.value.isActive('bulletList') && isDashListMode.value) {
    // Toggle off dash list - convert back to regular bullet list
    isDashListMode.value = false
    // Remove dash-list class
    nextTick(() => {
      const editorElement = editor.value?.view.dom as HTMLElement
      if (editorElement) {
        const dashLists = editorElement.querySelectorAll('ul.dash-list')
        dashLists.forEach((ul) => {
          const ulElement = ul as HTMLElement
          ulElement.classList.remove('dash-list')
          ulElement.style.listStyle = ''
          ulElement.style.listStyleType = ''
        })
      }
    })
  } else {
    // Toggle on or convert to dash list
    if (!editor.value.isActive('bulletList')) {
      // Not in bullet list, create one in dash mode
      isDashListMode.value = true
      editor.value.chain().focus().toggleBulletList().run()
    } else {
      // Already in bullet list, convert to dash mode
      isDashListMode.value = true
    }
    
    // Add dash-list class to all bullet lists - use multiple attempts for reliability
    const applyDashClass = () => {
      const editorElement = editor.value?.view.dom as HTMLElement
      if (editorElement) {
        const bulletLists = editorElement.querySelectorAll('ul:not([data-type="taskList"])')
        bulletLists.forEach((ul) => {
          const ulElement = ul as HTMLElement
          if (!ulElement.classList.contains('dash-list')) {
            ulElement.classList.add('dash-list')
            // Also set inline styles as fallback to ensure bullets are hidden
            ulElement.style.listStyle = 'none'
            ulElement.style.listStyleType = 'none'
            // Also apply styles to list items
            const listItems = ulElement.querySelectorAll('li')
            listItems.forEach((li) => {
              const liElement = li as HTMLElement
              liElement.style.listStyle = 'none'
              liElement.style.listStyleType = 'none'
            })
          }
        })
      }
    }
    
    // Apply immediately and multiple times to catch delayed DOM updates
    nextTick(() => {
      applyDashClass()
      setTimeout(applyDashClass, 10)
      setTimeout(applyDashClass, 50)
      setTimeout(applyDashClass, 100)
      setTimeout(applyDashClass, 200)
    })
  }
}

const isDashListActive = (): boolean => {
  if (!editor.value) return false
  return editor.value.isActive('bulletList') && isDashListMode.value
}

const handleToggleBulletList = () => {
  const activeEditor = getActiveEditor()
  if (activeEditor) {
    // If we're in dash mode and using content editor, turn it off first
    if (isDashListMode.value && activeEditor === editor.value) {
      isDashListMode.value = false
      // Remove dash-list class from all lists
      nextTick(() => {
        const editorElement = activeEditor.view.dom
        if (editorElement) {
          const dashLists = editorElement.querySelectorAll('ul.dash-list')
          dashLists.forEach((ul) => {
            ul.classList.remove('dash-list')
          })
        }
      })
    }
    // Toggle bullet list
    activeEditor.chain().focus().toggleBulletList().run()
  }
}

const handleShareEmail = () => {
  // Get title from titleEditor if available (most up-to-date), otherwise from noteForm
  const titleHtml = titleEditor.value?.getHTML() || noteForm.value.title || ''
  
  // Check if we have a valid title
  if (!editingNoteId.value && !titleHtml.trim()) {
    alert('Please save the note first before sharing')
    return
  }

  // Get content from editor if available (most up-to-date), otherwise from noteForm
  const contentHtml = editor.value?.getHTML() || noteForm.value.content || ''

  // Strip HTML from all fields for clean email content
  const cleanTitle = stripHtml(titleHtml)
  const cleanDescription = noteForm.value.description ? stripHtml(noteForm.value.description) : ''
  const cleanContent = stripHtml(contentHtml)

  // Format professional email body
  let bodyParts: string[] = []
  
  if (cleanDescription) {
    bodyParts.push(cleanDescription)
  }
  
  if (cleanContent && cleanContent !== 'No additional text') {
    bodyParts.push(cleanContent)
  }
  
  const body = bodyParts.length > 0 ? bodyParts.join('\n\n') : cleanContent

  const subject = encodeURIComponent(cleanTitle)
  const mailtoLink = `mailto:?subject=${subject}&body=${encodeURIComponent(body)}`
  window.open(mailtoLink)
}

const handleShareTelegram = () => {
  // Helper function to extract clean text from HTML with better formatting
  const extractCleanText = (html: string | undefined | null, preserveLineBreaks: boolean = false): string => {
    if (!html || !html.trim()) return ''
    
    try {
      // Create temporary div to parse HTML
      const tempDiv = document.createElement('div')
      tempDiv.innerHTML = html.trim()
      
      // Extract text content
      let extracted = tempDiv.textContent || tempDiv.innerText || ''
      
      // Clean up text based on preserveLineBreaks flag
      if (preserveLineBreaks) {
        // Preserve line breaks: convert <br> and block elements to newlines
        // Replace <br> tags with newlines
        extracted = html.replace(/<br\s*\/?>/gi, '\n')
          .replace(/<\/p>/gi, '\n\n')
          .replace(/<\/div>/gi, '\n')
          .replace(/<\/li>/gi, '\n')
          .replace(/<[^>]*>/g, '') // Remove remaining HTML tags
          .replace(/&nbsp;/g, ' ')
          .replace(/&amp;/g, '&')
          .replace(/&lt;/g, '<')
          .replace(/&gt;/g, '>')
        // Clean up multiple newlines (keep max 2)
        extracted = extracted.replace(/\n{3,}/g, '\n\n')
      } else {
        // For title/description: single line, clean whitespace
        extracted = extracted.replace(/\s+/g, ' ')
      }
      
      // Trim and return
      return extracted.trim()
    } catch (error) {
      // Fallback: basic regex cleanup
      return html.replace(/<[^>]*>/g, '')
        .replace(/&nbsp;/g, ' ')
        .replace(/&amp;/g, '&')
        .replace(/\s+/g, preserveLineBreaks ? '\n' : ' ')
        .trim()
    }
  }

  // Get title from titleEditor if available (most up-to-date), otherwise from noteForm
  const titleHtml = titleEditor.value?.getHTML() || noteForm.value.title || ''
  
  // Get content from editor if available (most up-to-date), otherwise from noteForm
  const contentHtml = editor.value?.getHTML() || noteForm.value.content || ''

  // Check if we have at least title or content to share
  if (!titleHtml.trim() && !contentHtml.trim()) {
    alert('Please add some content to the note before sharing')
    return
  }
  
  // Extract clean text from all fields
  // Title and description: single line format
  const cleanTitle = extractCleanText(titleHtml, false)
  const cleanDescription = noteForm.value.description ? extractCleanText(noteForm.value.description, false) : ''
  // Content: preserve line breaks for better readability
  const cleanContent = extractCleanText(contentHtml, true)

  // Format professional share message
  let textParts: string[] = []
  
  // Add title as main heading (always include if available)
  if (cleanTitle) {
    textParts.push(`📝 ${cleanTitle}`)
  }
  
  // Add description if available (separate section)
  if (cleanDescription) {
    textParts.push(cleanDescription)
  }
  
  // Add content if available (preserve formatting, truncate if too long)
  if (cleanContent) {
    const maxContentLength = 2000
    let formattedContent = cleanContent
    
    // Truncate if too long, but try to break at word boundary
    if (formattedContent.length > maxContentLength) {
      const truncated = formattedContent.substring(0, maxContentLength)
      const lastSpace = truncated.lastIndexOf(' ')
      formattedContent = lastSpace > maxContentLength * 0.9 
        ? truncated.substring(0, lastSpace) + '...'
        : truncated + '...'
    }
    
    textParts.push(formattedContent)
  }
  
  // Ensure we have at least something to share
  if (textParts.length === 0) {
    alert('No content available to share')
    return
  }
  
  // Join all parts with double line breaks for clear separation
  const text = textParts.join('\n\n').replace(/\n{3,}/g, '\n\n') // Clean up excessive newlines

  // Telegram share link (opens Telegram if installed, otherwise web)
  const telegramLink = `https://t.me/share/url?url=${encodeURIComponent(window.location.href)}&text=${encodeURIComponent(text)}`
  window.open(telegramLink, '_blank')
}

const toggleSidebar = () => {
  sidebarVisible.value = !sidebarVisible.value
}

const handleNewFolder = () => {
  newFolderName.value = ''
  showFolderModal.value = true
}

// Helper function to close sidebar on mobile
const closeSidebarOnMobile = () => {
  if (window.innerWidth < 1024) {
    sidebarVisible.value = false
  }
}

const selectFolder = (folderId: string) => {
  selectedFolderId.value = folderId
  currentView.value = 'folder'
  searchQuery.value = ''
  closeSidebarOnMobile()
}

const getNotesInFolder = (folderId: string) => {
  return notesStore.notes.filter(note => note.folderId === folderId)
}

const createFolder = async () => {
  if (!newFolderName.value.trim()) {
    return
  }
  
  const folder = await foldersStore.createFolder({ name: newFolderName.value.trim() })
  if (folder) {
    showFolderModal.value = false
    newFolderName.value = ''
    // Automatically select the new folder
    selectFolder(folder.id)
  }
}

const closeFolderModal = () => {
  showFolderModal.value = false
  newFolderName.value = ''
}

const showFolderContextMenu = (event: MouseEvent, folderId: string) => {
  event.preventDefault()
  contextMenuPosition.value = { x: event.clientX, y: event.clientY }
  contextMenuFolderId.value = folderId
  showContextMenu.value = true
}

const closeContextMenu = () => {
  showContextMenu.value = false
  contextMenuFolderId.value = null
}

const handleRenameFolder = () => {
  if (!contextMenuFolderId.value) return
  const folder = foldersStore.folders.find(f => f.id === contextMenuFolderId.value)
  if (folder) {
    renamingFolderId.value = folder.id
    renameFolderName.value = folder.name
    showRenameFolderModal.value = true
  }
  closeContextMenu()
}

const handleDeleteFolder = () => {
  if (!contextMenuFolderId.value) return
  deletingFolderId.value = contextMenuFolderId.value
  showDeleteFolderModal.value = true
  closeContextMenu()
}

const renameFolder = async () => {
  if (!renamingFolderId.value || !renameFolderName.value.trim()) {
    return
  }
  
  const folder = await foldersStore.updateFolder(renamingFolderId.value, { name: renameFolderName.value.trim() })
  if (folder) {
    showRenameFolderModal.value = false
    renamingFolderId.value = null
    renameFolderName.value = ''
  }
}

const closeRenameFolderModal = () => {
  showRenameFolderModal.value = false
  renamingFolderId.value = null
  renameFolderName.value = ''
}

const deleteFolder = async () => {
  if (!deletingFolderId.value) return
  
  const success = await foldersStore.deleteFolder(deletingFolderId.value)
  if (success) {
    // If the deleted folder was selected, clear selection
    if (selectedFolderId.value === deletingFolderId.value) {
      selectedFolderId.value = null
      currentView.value = 'all'
    }
    showDeleteFolderModal.value = false
    deletingFolderId.value = null
  }
}

const closeDeleteFolderModal = () => {
  showDeleteFolderModal.value = false
  deletingFolderId.value = null
}

const formatDate = (date: Date): string => {
  const now = new Date()
  const noteDate = new Date(date)
  const diffMs = now.getTime() - noteDate.getTime()
  const diffMins = Math.floor(diffMs / 60000)
  const diffHours = Math.floor(diffMs / 3600000)
  const diffDays = Math.floor(diffMs / 86400000)

  // Get time of day indicator
  const getTimeOfDay = (date: Date): string => {
    const hours = date.getHours()
    if (hours >= 5 && hours < 12) return 'Morning'
    if (hours >= 12 && hours < 17) return 'Afternoon'
    if (hours >= 17 && hours < 21) return 'Evening'
    return 'Night'
  }

  // Format time
  const formatTime = (date: Date): string => {
    return date.toLocaleTimeString('en-US', {
      hour: 'numeric',
      minute: '2-digit',
      hour12: true
    })
  }

  // Format date
  const formatDateOnly = (date: Date): string => {
    const today = new Date()
    const yesterday = new Date(today)
    yesterday.setDate(yesterday.getDate() - 1)

    const noteDay = new Date(date.getFullYear(), date.getMonth(), date.getDate())
    const todayDay = new Date(today.getFullYear(), today.getMonth(), today.getDate())
    const yesterdayDay = new Date(yesterday.getFullYear(), yesterday.getMonth(), yesterday.getDate())

    if (noteDay.getTime() === todayDay.getTime()) {
      return 'Today'
    } else if (noteDay.getTime() === yesterdayDay.getTime()) {
      return 'Yesterday'
    } else {
      return date.toLocaleDateString('en-US', {
    month: 'short',
    day: 'numeric',
        year: date.getFullYear() !== now.getFullYear() ? 'numeric' : undefined
      })
    }
  }

  // Very recent (less than 1 minute)
  if (diffMins < 1) {
    return `Just now • ${formatTime(noteDate)}`
  }

  // Recent (less than 1 hour)
  if (diffMins < 60) {
    return `${diffMins}m ago • ${formatTime(noteDate)}`
  }

  // Today (less than 24 hours)
  if (diffHours < 24) {
    const timeOfDay = getTimeOfDay(noteDate)
    return `${formatTime(noteDate)} • ${timeOfDay}`
  }

  // This week (less than 7 days)
  if (diffDays < 7) {
    const dateStr = formatDateOnly(noteDate)
    const timeOfDay = getTimeOfDay(noteDate)
    return `${dateStr} • ${formatTime(noteDate)} • ${timeOfDay}`
  }

  // Older notes
  const dateStr = formatDateOnly(noteDate)
  const timeOfDay = getTimeOfDay(noteDate)
  return `${dateStr} • ${formatTime(noteDate)} • ${timeOfDay}`
}

const getSortFieldLabel = (): string => {
  const labels: Record<string, string> = {
    'updatedAt': 'Date modified',
    'createdAt': 'Date created',
    'title': 'Title'
  }
  return labels[sortField.value] || 'Date modified'
}

const toggleSortField = () => {
  const fields: Array<'createdAt' | 'updatedAt' | 'title'> = ['updatedAt', 'createdAt', 'title']
  const currentIndex = fields.indexOf(sortField.value)
  const nextIndex = (currentIndex + 1) % fields.length
  sortField.value = fields[nextIndex]
}

// Strip HTML tags for preview
const stripHtml = (html: string | undefined): string => {
  if (!html || typeof html !== 'string') {
    return 'No additional text'
  }
  
  // If it's already plain text (no HTML tags), return as is
  if (!html.includes('<') && !html.includes('>')) {
    return html.trim() || 'No additional text'
  }
  
  try {
    const tmp = document.createElement('div')
    tmp.innerHTML = html
    const text = tmp.textContent || tmp.innerText || ''
    // Remove extra whitespace and newlines, but preserve single spaces
    const cleaned = text.trim().replace(/\s+/g, ' ')
    return cleaned || 'No additional text'
  } catch (error) {
    // Fallback: try to remove HTML tags with regex if DOM parsing fails
    let cleaned = html
      .replace(/<[^>]*>/g, '') // Remove HTML tags
      .replace(/&nbsp;/g, ' ') // Replace &nbsp; with space
      .replace(/&amp;/g, '&') // Replace &amp; with &
      .replace(/&lt;/g, '<') // Replace &lt; with <
      .replace(/&gt;/g, '>') // Replace &gt; with >
      .replace(/&quot;/g, '"') // Replace &quot; with "
      .replace(/&#39;/g, "'") // Replace &#39; with '
      .trim()
      .replace(/\s+/g, ' ') // Remove extra whitespace
    return cleaned || 'No additional text'
  }
}

// Format content for card preview (preserves list structure and line breaks)
const formatContentPreview = (html: string | undefined): string => {
  if (!html || typeof html !== 'string') {
    return 'No additional text'
  }
  
  // If it's already plain text (no HTML tags), return as is
  if (!html.includes('<') && !html.includes('>')) {
    return html.trim() || 'No additional text'
  }
  
  try {
    // Step 1: First, convert lists to text format
    const tmp = document.createElement('div')
    tmp.innerHTML = html
    
    // Convert lists inline - replace with text nodes that preserve newlines
    const orderedLists = tmp.querySelectorAll('ol')
    orderedLists.forEach((ol) => {
      const items = ol.querySelectorAll('li')
      const listText = Array.from(items).map((li, index) => {
        const text = li.textContent || ''
        return `${index + 1}. ${text}`
      }).join('\n')
      const textNode = document.createTextNode(listText)
      ol.parentNode?.replaceChild(textNode, ol)
    })
    
    const unorderedLists = tmp.querySelectorAll('ul:not([data-type="taskList"])')
    unorderedLists.forEach((ul) => {
      const isDashList = ul.classList.contains('dash-list')
      const items = ul.querySelectorAll('li')
      const listText = Array.from(items).map((li) => {
        const text = li.textContent || ''
        const bullet = isDashList ? '–' : '•'
        return `${bullet} ${text}`
      }).join('\n')
      const textNode = document.createTextNode(listText)
      ul.parentNode?.replaceChild(textNode, ul)
    })
    
    const taskLists = tmp.querySelectorAll('ul[data-type="taskList"]')
    taskLists.forEach((ul) => {
      const items = ul.querySelectorAll('li')
      const listText = Array.from(items).map((li) => {
        const checkbox = li.querySelector('input[type="checkbox"]') as HTMLInputElement | null
        const isChecked = checkbox?.checked || false
        const text = li.textContent || ''
        const checkboxChar = isChecked ? '☑' : '☐'
        return `${checkboxChar} ${text}`
      }).join('\n')
      const textNode = document.createTextNode(listText)
      ul.parentNode?.replaceChild(textNode, ul)
    })
    
    // Step 3: Now extract text while preserving paragraph structure
    // Walk through the DOM and extract text with line breaks
    const lines: string[] = []
    
    const processNode = (node: Node) => {
      if (node.nodeType === Node.TEXT_NODE) {
        const text = node.textContent?.trim()
        if (text) {
          lines.push(text)
        }
      } else if (node.nodeType === Node.ELEMENT_NODE) {
        const el = node as Element
        const tagName = el.tagName.toLowerCase()
        
        if (tagName === 'p') {
          // Paragraph: extract text and add newline
          const text = el.textContent?.trim()
          if (text) {
            lines.push(text)
          }
        } else if (tagName === 'br') {
          // Line break: add empty line
          lines.push('')
        } else if (tagName === 'div' && el.children.length === 0) {
          // Empty div or div with only text: extract and add newline
          const text = el.textContent?.trim()
          if (text) {
            lines.push(text)
          }
        } else {
          // Other elements: process children recursively
          Array.from(el.childNodes).forEach(processNode)
        }
      }
    }
    
    // Process all top-level nodes
    Array.from(tmp.childNodes).forEach(processNode)
    
    // Join lines with newlines
    let result = lines.join('\n')
    
    // Step 4: Clean up and normalize
    const cleaned = result
      .replace(/\r\n/g, '\n') // Normalize line endings
      .replace(/\r/g, '\n') // Normalize line endings
      .split('\n')
      .map(line => line.trim())
      .filter(line => line.length > 0) // Remove completely empty lines
      .join('\n')
      .replace(/\n{3,}/g, '\n\n') // Max 2 consecutive newlines
      .trim()
    
    return cleaned || 'No additional text'
  } catch (error) {
    // Fallback: try to preserve line breaks with regex
    let cleaned = html
      .replace(/<p[^>]*>/gi, '') // Remove opening <p> tags
      .replace(/<\/p>/gi, '\n') // Replace closing </p> with newline
      .replace(/<br\s*\/?>/gi, '\n') // Replace <br> with newline
      .replace(/<[^>]*>/g, '') // Remove remaining HTML tags
      .replace(/&nbsp;/g, ' ') // Replace &nbsp; with space
      .replace(/&amp;/g, '&') // Replace &amp; with &
      .replace(/&lt;/g, '<') // Replace &lt; with <
      .replace(/&gt;/g, '>') // Replace &gt; with >
      .replace(/&quot;/g, '"') // Replace &quot; with "
      .replace(/&#39;/g, "'") // Replace &#39; with '
      .replace(/\r\n/g, '\n') // Normalize line endings
      .replace(/\r/g, '\n') // Normalize line endings
      .split('\n')
      .map(line => line.trim())
      .join('\n')
      .replace(/\n{3,}/g, '\n\n') // Max 2 consecutive newlines
      .trim()
    return cleaned || 'No additional text'
  }
}

// Group notes by time period
const groupNotesByTime = (notes: Note[]) => {
  const now = new Date()
  const today = new Date(now.getFullYear(), now.getMonth(), now.getDate())
  const sevenDaysAgo = new Date(today.getTime() - 7 * 24 * 60 * 60 * 1000)
  const thirtyDaysAgo = new Date(today.getTime() - 30 * 24 * 60 * 60 * 1000)

  const groups: Record<string, Note[]> = {
    'Today': [],
    'Previous 7 Days': [],
    'Previous 30 Days': [],
  }

  const yearGroups: Record<string, Note[]> = {}

  notes.forEach(note => {
    // Use deletedAt for deleted notes, otherwise use updatedAt
    const dateToUse = note.deleted && note.deletedAt ? note.deletedAt : note.updatedAt
    const noteDate = new Date(dateToUse)
    const noteDay = new Date(noteDate.getFullYear(), noteDate.getMonth(), noteDate.getDate())

    if (noteDay.getTime() === today.getTime()) {
      groups['Today'].push(note)
    } else if (noteDay >= sevenDaysAgo) {
      groups['Previous 7 Days'].push(note)
    } else if (noteDay >= thirtyDaysAgo) {
      groups['Previous 30 Days'].push(note)
    } else {
      const year = noteDate.getFullYear().toString()
      if (!yearGroups[year]) {
        yearGroups[year] = []
      }
      yearGroups[year].push(note)
    }
  })

  // Merge year groups
  Object.keys(yearGroups)
    .sort((a, b) => parseInt(b) - parseInt(a))
    .forEach(year => {
      groups[year] = yearGroups[year]
    })

  // Remove empty groups
  Object.keys(groups).forEach(key => {
    if (groups[key].length === 0) {
      delete groups[key]
    }
  })

  return groups
}

// Get displayed notes based on current view
const displayedNotes = computed(() => {
  if (currentView.value === 'deleted') {
    // Apply filter to deleted notes
    let result = [...notesStore.deletedNotes]
    
    if (searchQuery.value) {
      const query = searchQuery.value.toLowerCase()
      result = result.filter(note =>
        stripHtml(note.title).toLowerCase().includes(query) ||
        stripHtml(note.content).toLowerCase().includes(query)
      )
    }

    result.sort((a, b) => {
      const field = sortField.value
      let aValue: any = a[field]
      let bValue: any = b[field]

      if (field === 'createdAt' || field === 'updatedAt') {
        aValue = new Date(aValue).getTime()
        bValue = new Date(bValue).getTime()
      } else {
        aValue = aValue.toLowerCase()
        bValue = bValue.toLowerCase()
      }

      if (sortOrder.value === 'asc') {
        return aValue > bValue ? 1 : -1
      } else {
        return aValue < bValue ? 1 : -1
      }
    })

    return result
  }
  
  if (currentView.value === 'folder' && selectedFolderId.value) {
    // Folder view: Show notes in selected folder
    let result = notesStore.notes.filter(note => note.folderId === selectedFolderId.value)
    
    if (searchQuery.value) {
      const query = searchQuery.value.toLowerCase()
      result = result.filter(note =>
        stripHtml(note.title).toLowerCase().includes(query) ||
        stripHtml(note.content).toLowerCase().includes(query)
      )
    }

    result.sort((a, b) => {
      const field = sortField.value
      let aValue: any = a[field]
      let bValue: any = b[field]

      if (field === 'createdAt' || field === 'updatedAt') {
        aValue = new Date(aValue).getTime()
        bValue = new Date(bValue).getTime()
      } else {
        aValue = aValue.toLowerCase()
        bValue = bValue.toLowerCase()
      }

      if (sortOrder.value === 'asc') {
        return aValue > bValue ? 1 : -1
      } else {
        return aValue < bValue ? 1 : -1
      }
    })

    return result
  }
  
  return notesStore.filteredAndSortedNotes
})

const groupedNotes = computed(() => {
  return groupNotesByTime(displayedNotes.value)
})
</script>

<style scoped>
.line-clamp-2 {
  display: -webkit-box;
  -webkit-line-clamp: 2;
  line-clamp: 2;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

.line-clamp-3 {
  display: -webkit-box;
  -webkit-line-clamp: 3;
  line-clamp: 3;
  -webkit-box-orient: vertical;
  overflow: hidden;
}

/* Title Editor Styles */
:deep(.title-editor .ProseMirror) {
  outline: none;
  min-height: 44px;
  padding: 0;
  font-size: 1.25rem;
  line-height: 1.75rem;
  font-weight: 500;
  color: white !important;
  user-select: text;
  -webkit-user-select: text;
  -moz-user-select: text;
  -ms-user-select: text;
}

:deep(.title-editor .ProseMirror p) {
  margin: 0;
  padding: 0;
}

:deep(.title-editor .ProseMirror p.is-editor-empty:first-child::before) {
  color: #9ca3af;
  content: attr(data-placeholder);
  float: left;
  height: 0;
  pointer-events: none;
}

/* TipTap Editor Styles */
:deep(.ProseMirror) {
  outline: none;
  min-height: 300px;
  max-height: calc(100vh - 400px);
  overflow-y: auto;
  user-select: text;
  -webkit-user-select: text;
  -moz-user-select: text;
  -ms-user-select: text;
}

:deep(.ProseMirror p.is-editor-empty:first-child::before) {
  color: #9ca3af;
  content: attr(data-placeholder);
  float: left;
  height: 0;
  pointer-events: none;
}

:deep(.ProseMirror img) {
  max-width: 100%;
  height: auto;
  border-radius: 8px;
  margin: 1rem 0;
}

:deep(.ProseMirror ul[data-type="taskList"]) {
  list-style: none;
  padding: 0;
}

:deep(.ProseMirror ul[data-type="taskList"] li) {
  display: flex;
  align-items: flex-start;
  margin: 0.5rem 0;
}

:deep(.ProseMirror ul[data-type="taskList"] li > label) {
  flex: 0 0 auto;
  margin-right: 0.5rem;
  user-select: none;
}

:deep(.ProseMirror ul[data-type="taskList"] li > div) {
  flex: 1 1 auto;
}

:deep(.ProseMirror ul[data-type="taskList"] input[type="checkbox"]) {
  cursor: pointer;
}


:deep(.ProseMirror a.file-attachment) {
  display: inline-flex;
  align-items: center;
  gap: 0.5rem;
  padding: 0.5rem 1rem;
  background-color: #f3f4f6;
  border: 1px solid #e5e7eb;
  border-radius: 6px;
  text-decoration: none;
  color: #374151;
  transition: all 0.2s;
}

:deep(.ProseMirror a.file-attachment:hover) {
  background-color: #e5e7eb;
  border-color: #d1d5db;
}



.dark :deep(.ProseMirror a.file-attachment) {
  background-color: #374151;
  border-color: #4b5563;
  color: #e5e7eb;
}

.dark :deep(.ProseMirror a.file-attachment:hover) {
  background-color: #4b5563;
  border-color: #6b7280;
}

/* Dash List Styling */
:deep(.ProseMirror ul.dash-list),
:deep(.prose ul.dash-list),
:deep(.ProseMirror.prose ul.dash-list),
:deep(.prose.prose-sm ul.dash-list),
:deep(.prose.prose-lg ul.dash-list),
:deep(.prose.prose-2xl ul.dash-list) {
  list-style: none !important;
  list-style-type: none !important;
  padding-left: 1.5rem !important;
  margin-left: 0 !important;
}

:deep(.ProseMirror ul.dash-list li),
:deep(.prose ul.dash-list li),
:deep(.ProseMirror.prose ul.dash-list li),
:deep(.prose.prose-sm ul.dash-list li),
:deep(.prose.prose-lg ul.dash-list li),
:deep(.prose.prose-2xl ul.dash-list li) {
  position: relative !important;
  padding-left: 1.25rem !important;
  list-style: none !important;
  list-style-type: none !important;
  margin-left: 0 !important;
}

:deep(.ProseMirror ul.dash-list li::marker),
:deep(.prose ul.dash-list li::marker),
:deep(.ProseMirror.prose ul.dash-list li::marker),
:deep(.prose.prose-sm ul.dash-list li::marker),
:deep(.prose.prose-lg ul.dash-list li::marker),
:deep(.prose.prose-2xl ul.dash-list li::marker) {
  display: none !important;
  content: '' !important;
}

:deep(.ProseMirror ul.dash-list li::before),
:deep(.prose ul.dash-list li::before),
:deep(.ProseMirror.prose ul.dash-list li::before),
:deep(.prose.prose-sm ul.dash-list li::before),
:deep(.prose.prose-lg ul.dash-list li::before),
:deep(.prose.prose-2xl ul.dash-list li::before) {
  content: '–' !important;
  position: absolute !important;
  left: 0 !important;
  color: #6b7280 !important;
  font-weight: 600 !important;
  display: inline-block !important;
  width: 1em !important;
}

.dark :deep(.ProseMirror ul.dash-list li::before),
.dark :deep(.prose ul.dash-list li::before),
.dark :deep(.ProseMirror.prose ul.dash-list li::before),
.dark :deep(.prose.prose-sm ul.dash-list li::before),
.dark :deep(.prose.prose-lg ul.dash-list li::before),
.dark :deep(.prose.prose-2xl ul.dash-list li::before) {
  color: #9ca3af !important;
}

/* Regular Bullet List (not dash) */
:deep(.ProseMirror ul:not(.dash-list):not([data-type="taskList"])) {
  list-style-type: disc;
  padding-left: 1.5rem;
}

:deep(.ProseMirror ul:not(.dash-list):not([data-type="taskList"]) li) {
  margin: 0.25rem 0;
}

/* Numbered List */
:deep(.ProseMirror ol) {
  list-style-type: decimal;
  padding-left: 1.5rem;
}

:deep(.ProseMirror ol li) {
  margin: 0.25rem 0;
}

/* Table Styling */
:deep(.ProseMirror table) {
  border-collapse: separate;
  border-spacing: 0;
  margin: 1rem 0;
  max-width: 90%;
  width: 25%;
  border: 1px solid #374151;
  border-radius: 8px;
  overflow: hidden;
}

:deep(.ProseMirror table td),
:deep(.ProseMirror table th) {
  border: 1px solid #374151;
  padding: 0.5rem 0.75rem;
  text-align: left;
}

:deep(.ProseMirror table th) {
  font-weight: 600;
}

/* Round top corners */
:deep(.ProseMirror table tr:first-child th:first-child),
:deep(.ProseMirror table tr:first-child td:first-child) {
  border-top-left-radius: 8px;
}

:deep(.ProseMirror table tr:first-child th:last-child),
:deep(.ProseMirror table tr:first-child td:last-child) {
  border-top-right-radius: 8px;
}

/* Round bottom corners */
:deep(.ProseMirror table tr:last-child td:first-child) {
  border-bottom-left-radius: 8px;
}

:deep(.ProseMirror table tr:last-child td:last-child) {
  border-bottom-right-radius: 8px;
}

.dark :deep(.ProseMirror table) {
  border-color: #1f2937;
}

.dark :deep(.ProseMirror table td),
.dark :deep(.ProseMirror table th) {
  border-color: #374151;
  
}

</style>
