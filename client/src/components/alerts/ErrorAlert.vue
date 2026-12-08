<script setup lang="ts">
defineProps<{
  message: string
}>()
</script>

<template>
  <div role="alert" class="rounded-lg border border-danger-line bg-danger-soft px-4 py-3 text-sm text-danger-fg">
    {{ message }}
  </div>
</template>
