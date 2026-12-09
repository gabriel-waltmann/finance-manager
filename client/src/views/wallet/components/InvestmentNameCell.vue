<script setup lang="ts">
defineProps<{
  name: string
  ticker: string | null
}>()
</script>

<template>
  <div>
    <p class="font-medium text-fg">{{ name }}</p>
    <p v-if="ticker" class="text-xs text-fg-subtle">{{ ticker }}</p>
  </div>
</template>
