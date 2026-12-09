<script setup lang="ts">
import { PhWallet } from '@phosphor-icons/vue'
import { RouterLink, RouterView } from 'vue-router'
import ThemeToggle from './components/buttons/ThemeToggle.vue'
import ToastHost from './components/toasts/HostToast.vue'

const navItems = [
  { to: '/', label: 'Dashboard' },
  { to: '/wallet', label: 'Wallet' },
  { to: '/transactions', label: 'Transactions' },
  { to: '/imports', label: 'Imports' },
  { to: '/auto-assign', label: 'Auto assign' },
  { to: '/person', label: 'Person' },
  { to: '/category', label: 'Categories' },
] as const
</script>

<template>
  <div class="min-h-dvh bg-canvas text-fg">
    <header class="border-b border-line bg-surface">
      <div class="mx-auto flex max-w-7xl flex-col gap-4 px-4 py-4 sm:px-6 lg:flex-row lg:items-center lg:justify-between lg:px-8">
        <div class="flex items-center gap-3">
          <div class="flex size-10 shrink-0 items-center justify-center rounded-lg bg-accent-soft text-accent-fg">
            <PhWallet :size="24" weight="duotone" aria-hidden="true" />
          </div>
          <div>
            <p class="text-lg font-semibold text-fg">Finance Manager</p>
            <p class="text-sm text-fg-subtle">Transactions, people, and categories</p>
          </div>
        </div>

        <div class="flex flex-wrap items-center justify-between gap-3">
          <nav class="flex flex-wrap gap-2" aria-label="Main navigation">
            <RouterLink
              v-for="item in navItems"
              :key="item.to"
              :to="item.to"
              class="rounded-md px-3 py-2 text-sm font-medium text-fg-muted hover:bg-surface-muted hover:text-fg focus:outline-none focus:ring-2 focus:ring-accent"
              active-class="bg-accent-soft text-accent-fg"
            >
              {{ item.label }}
            </RouterLink>
          </nav>

          <ThemeToggle />
        </div>
      </div>
    </header>

    <main class="mx-auto max-w-7xl px-4 py-6 sm:px-6 lg:px-8">
      <RouterView />
    </main>

    <ToastHost />
  </div>
</template>
