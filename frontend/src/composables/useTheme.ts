
import { ref, watch } from 'vue'

export type Theme = 'light' | 'dark'

const savedTheme = localStorage.getItem('agenda-theme')

const theme = ref<Theme>(
  savedTheme === 'dark' ? 'dark' : 'light'
)

watch(theme, (newTheme) => {
  localStorage.setItem('agenda-theme', newTheme)
})

export function useTheme() {
  function toggleTheme() {
    theme.value = theme.value === 'light' ? 'dark' : 'light'
  }

  return {
    theme,
    toggleTheme,
  }
}
