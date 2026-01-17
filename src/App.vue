<template>
  <div class="dark">
    <div class="min-h-screen bg-gray-50 dark:bg-dark-bg transition-colors">
      <RouterView />
    </div>
  </div>
</template>

<script setup lang="ts">
import { RouterView } from 'vue-router'
</script>
