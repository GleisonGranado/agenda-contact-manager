<script setup lang="ts">
import { ref, onMounted, computed } from 'vue'
import { useTheme } from './composables/useTheme'
import contactService from './services/contactService'
import ContactModal from './components/contacts/ContactModal.vue'
import type { Contact, ContactRequest } from './types/Contact'

const { theme, toggleTheme } = useTheme()

const contacts = ref<Contact[]>([])
const searchTerm = ref('')
const loading = ref(false)
const error = ref('')
const isContactModalOpen = ref(false)
const selectedContact = ref<Contact | null>(null)
const savingContact = ref(false)
const feedbackMessage = ref('')
const feedbackType = ref<'success' | 'error'>('success')
const contactToDelete = ref<Contact | null>(null)
const deletingContact = ref(false)
const deleteError = ref('')

const filteredContacts = computed(() => {
  const search = searchTerm.value.trim().toLowerCase()

  if (!search) {
    return contacts.value
  }

  return contacts.value.filter(contact =>
    contact.name.toLowerCase().includes(search) ||
    contact.email.toLowerCase().includes(search)
  )
})

function closeContactModal() {
  isContactModalOpen.value = false

  if (feedbackType.value === 'error') {
    feedbackMessage.value = ''
  }
}

async function loadContacts() {
  loading.value = true
  error.value = ''

  try {
    contacts.value = await contactService.getAll()
  } catch (err) {
    console.error('Error loading contacts:', err)
    error.value = 'Não foi possível carregar os contatos.'
  } finally {
    loading.value = false
  }
}

function handleEditContact(contact: Contact) {
  selectedContact.value = contact
  feedbackMessage.value = ''
  isContactModalOpen.value = true
}



function handleDeleteContact(contact: Contact) {
  contactToDelete.value = contact
  deleteError.value = ''
}

function closeDeleteModal() {
  if (deletingContact.value) return

  contactToDelete.value = null
  deleteError.value = ''
}

async function confirmDeleteContact() {
  if (!contactToDelete.value) return

  deletingContact.value = true
  deleteError.value = ''

  try {
    await contactService.delete(contactToDelete.value.id)

    contactToDelete.value = null
    feedbackType.value = 'success'
    feedbackMessage.value = 'Contato excluído com sucesso!'

    await loadContacts()
  } catch (err) {
    console.error('Error deleting contact:', err)
    deleteError.value = 'Não foi possível excluir o contato.'
  } finally {
    deletingContact.value = false
  }
}


function handleNewContact() {
  selectedContact.value = null
  feedbackMessage.value = ''
  isContactModalOpen.value = true
}

async function handleSaveContact(contact: ContactRequest) {
  savingContact.value = true
  feedbackMessage.value = ''

  try {
    if (selectedContact.value) {
      await contactService.update(selectedContact.value.id, contact)
      feedbackMessage.value = 'Contato atualizado com sucesso!'
    } else {
      await contactService.create(contact)
      feedbackMessage.value = 'Contato cadastrado com sucesso!'
    }

    feedbackType.value = 'success'
    isContactModalOpen.value = false
    selectedContact.value = null

    await loadContacts()
  } catch (err) {
    console.error('Error saving contact:', err)

    feedbackType.value = 'error'

    if (err && typeof err === 'object' && 'response' in err) {
      const response = (err as {
        response?: { data?: { message?: string } }
      }).response

      feedbackMessage.value =
        response?.data?.message ?? 'Não foi possível salvar o contato.'
    } else {
      feedbackMessage.value = 'Não foi possível conectar à API.'
    }
  } finally {
    savingContact.value = false
  }
}

onMounted(() => {
  loadContacts()
})

</script>

<template>
  <div class="app-shell" :data-theme="theme">
    <aside class="sidebar">
      <div class="brand">
        <div class="brand-icon">A</div>
        <span>Agenda</span>
      </div>

      <div class="sidebar-section">
        <span class="section-label">MENU PRINCIPAL</span>

        <nav>
          <a href="#" class="nav-item active">
            <span>▦</span>
            Contatos
          </a>
        </nav>
      </div>

      <div class="sidebar-footer">
        <div class="user-avatar">G</div>
        <div class="user-info">
          <strong>Administrador</strong>
          <span>Minha conta</span>
        </div>
      </div>
    </aside>

    <main class="main-content">
      <header class="topbar">
        <div>
          <span class="breadcrumb">Página inicial / Contatos</span>
        </div>

        <button class="theme-button" @click="toggleTheme"
          :aria-label="theme === 'light' ? 'Ativar tema escuro' : 'Ativar tema claro'">
          <span>{{ theme === 'light' ? '☾' : '☀' }}</span>
          {{ theme === 'light' ? 'Tema escuro' : 'Tema claro' }}
        </button>
      </header>

      <section class="page-content">
        <div class="page-heading">
          <div>
            <h1>Contatos</h1>
            <p>Gerencie seus contatos em um só lugar.</p>
          </div>

          <div class="heading-actions">
            <div class="search-container">
              <input v-model="searchTerm" type="text" placeholder="Buscar por nome ou e-mail..." class="search-input" />
            </div>

            <button class="add-button" @click="handleNewContact">
              <span>＋</span>
              Novo contato
            </button>
          </div>
        </div>

        <div class="content-card">
          <div class="card-heading">
            <div>
              <h2>Todos os contatos</h2>
              <p>Seus contatos cadastrados aparecerão aqui.</p>
            </div>
          </div>


          <div v-if="loading" class="empty-state loading-state">
            <div class="loading-spinner"></div>
            <h3>Carregando contatos...</h3>
            <p>Aguarde enquanto buscamos seus contatos.</p>
          </div>

          <div v-else-if="error" class="empty-state">
            <p>{{ error }}</p>
            <button class="add-button" @click="loadContacts">
              Tentar novamente
            </button>
          </div>

          <div v-else-if="contacts.length === 0" class="empty-state">
            <div class="empty-icon">♧</div>
            <h3>Nenhum contato por enquanto</h3>
            <p>Quando você cadastrar contatos, eles aparecerão nesta área.</p>
          </div>
          <div v-else-if="filteredContacts.length === 0" class="empty-state">
            <div class="empty-icon">⌕</div>
            <h3>Nenhum contato encontrado</h3>
            <p>
              Não encontramos contatos com "{{ searchTerm }}".
              Tente pesquisar por outro nome ou e-mail.
            </p>
          </div>

          <div v-else class="contacts-table-wrapper">
            <table class="contacts-table">

              <thead>
                <tr>
                  <th>Nome</th>
                  <th>E-mail</th>
                  <th>Telefone</th>
                  <th>Ações</th>
                </tr>
              </thead>

              <tbody>
                <tr v-for="contact in filteredContacts" :key="contact.id">
                  <td>{{ contact.name }}</td>
                  <td>{{ contact.email }}</td>
                  <td>{{ contact.phone }}</td>
                  <td>
                    <div class="table-actions">
                      <button class="edit-button" @click="handleEditContact(contact)">
                        Editar
                      </button>

                      <button class="delete-button" @click="handleDeleteContact(contact)">
                        Excluir
                      </button>
                    </div>
                  </td>
                </tr>
              </tbody>

            </table>
          </div>

        </div>
      </section>
    </main>

    <div v-if="feedbackMessage && feedbackType === 'success'" class="feedback-message success" role="status">
      {{ feedbackMessage }}
    </div>

    <ContactModal :is-open="isContactModalOpen" :loading="savingContact"
      :error-message="feedbackType === 'error' ? feedbackMessage : ''" :contact="selectedContact"
      @close="closeContactModal" @save="handleSaveContact" />

    <!-- Modal de confirmação de exclusão -->
    <div v-if="contactToDelete" class="modal-overlay" @click.self="closeDeleteModal">
      <section class="delete-modal" role="dialog" aria-modal="true" aria-labelledby="delete-modal-title">
        <div class="delete-modal-icon">
          !
        </div>

        <h2 id="delete-modal-title">Excluir contato?</h2>

        <p>
          Tem certeza de que deseja excluir
          <strong>{{ contactToDelete.name }}</strong>?
          Essa ação não poderá ser desfeita.
        </p>

        <div v-if="deleteError" class="delete-error" role="alert">
          {{ deleteError }}
        </div>

        <footer class="delete-modal-footer">
          <button type="button" class="cancel-button" :disabled="deletingContact" @click="closeDeleteModal">
            Cancelar
          </button>

          <button type="button" class="confirm-delete-button" :disabled="deletingContact" @click="confirmDeleteContact">
            {{ deletingContact ? 'Excluindo...' : 'Excluir contato' }}
          </button>
        </footer>
      </section>
    </div>

  </div>
</template>

<style>
* {
  box-sizing: border-box;
}

body {
  margin: 0;
  font-family: Inter, Arial, sans-serif;
}

button {
  font: inherit;
  cursor: pointer;
}

.app-shell {
  --background: #f5f7fb;
  --surface: #ffffff;
  --sidebar: #ffffff;
  --text: #172033;
  --text-muted: #7b8497;
  --border: #e8ebf1;
  --primary: #4263eb;
  --primary-hover: #3451d1;
  --active-background: #edf1ff;

  display: flex;
  min-height: 100vh;
  background: var(--background);
  color: var(--text);
  transition: background 0.2s, color 0.2s;
}

.app-shell[data-theme='dark'] {
  --background: #111827;
  --surface: #1f2937;
  --sidebar: #182231;
  --text: #f3f4f6;
  --text-muted: #9ca3af;
  --border: #303d50;
  --primary: #718bff;
  --primary-hover: #8da0ff;
  --active-background: #29365a;
}

/* Sidebar */

.sidebar {
  width: 250px;
  min-height: 100vh;
  padding: 28px 18px;
  display: flex;
  flex-direction: column;
  background: var(--sidebar);
  border-right: 1px solid var(--border);
}

.brand {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 0 10px;
  font-size: 21px;
  font-weight: 700;
}

.brand-icon {
  width: 36px;
  height: 36px;
  display: grid;
  place-items: center;
  border-radius: 10px;
  background: var(--primary);
  color: white;
}

.sidebar-section {
  margin-top: 55px;
}

.section-label {
  display: block;
  margin: 0 10px 14px;
  color: var(--text-muted);
  font-size: 10px;
  font-weight: 700;
  letter-spacing: 1px;
}

.nav-item {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 12px;
  border-radius: 8px;
  color: var(--text-muted);
  text-decoration: none;
  font-size: 14px;
}

.nav-item.active {
  background: var(--active-background);
  color: var(--primary);
  font-weight: 600;
}

.sidebar-footer {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-top: auto;
  padding: 18px 8px 0;
  border-top: 1px solid var(--border);
}

.user-avatar {
  width: 38px;
  height: 38px;
  display: grid;
  place-items: center;
  border-radius: 50%;
  background: var(--active-background);
  color: var(--primary);
  font-weight: 700;
}

.user-info {
  display: flex;
  flex-direction: column;
  gap: 4px;
  font-size: 12px;
}

.user-info span {
  color: var(--text-muted);
}

/* Main content */

.main-content {
  flex: 1;
  min-width: 0;
}

.topbar {
  height: 76px;
  padding: 0 40px;
  display: flex;
  align-items: center;
  justify-content: space-between;
  background: var(--surface);
  border-bottom: 1px solid var(--border);
}

.breadcrumb {
  color: var(--text-muted);
  font-size: 13px;
}

.theme-button {
  display: flex;
  align-items: center;
  gap: 9px;
  padding: 10px 14px;
  border: 1px solid var(--border);
  border-radius: 8px;
  background: var(--surface);
  color: var(--text);
  font-size: 13px;
}

.theme-button:hover {
  background: var(--background);
}

.page-content {
  max-width: 1250px;
  margin: 0 auto;
  padding: 42px 40px;
}

.page-heading {
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 20px;
  margin-bottom: 30px;
}

.page-heading h1 {
  margin: 0 0 8px;
  font-size: 27px;
}

.page-heading p,
.card-heading p {
  margin: 0;
  color: var(--text-muted);
  font-size: 14px;
}

.add-button {
  display: flex;
  align-items: center;
  gap: 8px;
  padding: 12px 17px;
  border: none;
  border-radius: 8px;
  background: var(--primary);
  color: white;
  font-size: 13px;
  font-weight: 600;
}

.add-button:hover {
  background: var(--primary-hover);
}

/* Contacts card */

.content-card {
  min-height: 350px;
  padding: 25px;
  border: 1px solid var(--border);
  border-radius: 12px;
  background: var(--surface);
}

.card-heading {
  padding-bottom: 22px;
  border-bottom: 1px solid var(--border);
}

.card-heading h2 {
  margin: 0 0 7px;
  font-size: 16px;
}

.empty-state {
  min-height: 260px;
  display: flex;
  flex-direction: column;
  align-items: center;
  justify-content: center;
  text-align: center;
  gap: 16px;
  padding: 48px 24px;
}

.empty-icon {
  width: 58px;
  height: 58px;
  display: grid;
  place-items: center;
  border-radius: 16px;
  background: var(--active-background);
  color: var(--primary);
  font-size: 30px;
}

.empty-state h3 {
  margin: 18px 0 8px;
  font-size: 16px;
}

.empty-state p {
  margin: 0;
  color: var(--text-muted);
  font-size: 13px;
}

.contacts-table-wrapper {
  width: 100%;
  overflow-x: auto;
}

.contacts-table {
  width: 100%;
  border-collapse: collapse;
  text-align: left;
}

.contacts-table th,
.contacts-table td {
  padding: 16px 12px;
  border-bottom: 1px solid var(--border);
  font-size: 13px;
}

.contacts-table th {
  color: var(--text-muted);
  font-weight: 600;
}

.contacts-table td {
  color: var(--text);
}

.contacts-table tbody tr:hover {
  background: var(--background);
}

@media (max-width: 700px) {
  .sidebar {
    width: 75px;
    padding: 20px 10px;
  }

  .brand {
    justify-content: center;
    padding: 0;
  }

  .brand>span,
  .section-label,
  .nav-item:not(.active) {
    display: none;
  }

  .nav-item.active {
    font-size: 0;
    justify-content: center;
    padding: 12px 0;
  }

  .nav-item.active span {
    font-size: 20px;
    line-height: 1;
    flex-shrink: 0;
  }

  .nav-item {
    justify-content: center;
  }

  .sidebar-footer {
    justify-content: center;
  }

  .user-info {
    display: none;
  }

  .topbar {
    padding: 0 18px;
  }

  .page-content {
    padding: 28px 18px;
  }

  .page-heading {
    align-items: flex-start;
    flex-direction: column;
  }
}

.feedback-message {
  margin-bottom: 18px;
  padding: 13px 16px;
  border-radius: 8px;
  font-size: 13px;
}

.feedback-message.success {
  background: #dcfce7;
  color: #166534;
}

.feedback-message.error {
  background: #fee2e2;
  color: #991b1b;
}

.app-shell[data-theme='dark'] .feedback-message.success {
  background: #163b2b;
  color: #86efac;
}


.edit-button {
  padding: 7px 13px;
  border: 1px solid var(--primary);
  border-radius: 7px;
  background: transparent;
  color: var(--primary);
  font-size: 12px;
  font-weight: 600;
  transition: background 0.2s, color 0.2s;
}

.edit-button:hover {
  background: var(--primary);
  color: white;
}


.table-actions {
  display: flex;
  align-items: center;
  gap: 8px;
}

.delete-button {
  padding: 7px 13px;
  border: 1px solid #dc2626;
  border-radius: 7px;
  background: transparent;
  color: #dc2626;
  font-size: 12px;
  font-weight: 600;
  transition: background 0.2s, color 0.2s;
}

.delete-button:hover {
  background: #dc2626;
  color: white;
}


/* Delete confirmation modal */

.delete-modal {
  position: relative;
  width: 100%;
  max-width: 420px;
  padding: 28px;
  border: 1px solid var(--border);
  border-radius: 14px;
  background: var(--surface);
  color: var(--text);
  text-align: center;
  box-shadow: 0 20px 60px rgba(0, 0, 0, 0.2);
}

.delete-modal-icon {
  width: 52px;
  height: 52px;
  display: grid;
  place-items: center;
  margin: 0 auto 18px;
  border-radius: 50%;
  background: #fee2e2;
  color: #dc2626;
  font-size: 26px;
  font-weight: 700;
}

.delete-modal h2 {
  margin: 0 0 12px;
  font-size: 20px;
}

.delete-modal p {
  margin: 0;
  color: var(--text-muted);
  font-size: 14px;
  line-height: 1.6;
}

.delete-modal p strong {
  color: var(--text);
}

.delete-error {
  margin-top: 18px;
  padding: 11px;
  border-radius: 8px;
  background: #fee2e2;
  color: #991b1b;
  font-size: 13px;
}

.delete-modal-footer {
  display: flex;
  justify-content: center;
  gap: 10px;
  margin-top: 28px;
}

.confirm-delete-button {
  padding: 11px 16px;
  border: none;
  border-radius: 8px;
  background: #dc2626;
  color: white;
  font-size: 13px;
  font-weight: 600;
  cursor: pointer;
}

.confirm-delete-button:hover:not(:disabled) {
  background: #b91c1c;
}

.confirm-delete-button:disabled,
.cancel-button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

/* Overlay do modal de exclusão */

.modal-overlay {
  position: fixed;
  inset: 0;
  z-index: 1000;
  display: grid;
  place-items: center;
  padding: 20px;
  background: rgba(0, 0, 0, 0.55);
  backdrop-filter: blur(3px);
}

.delete-modal .cancel-button {
  padding: 11px 16px;
  border: 1px solid var(--border);
  border-radius: 8px;
  background: var(--surface);
  color: var(--text);
  font-size: 13px;
  font-weight: 600;
  cursor: pointer;
  transition: all 0.2s ease;
}

.delete-modal .cancel-button:hover {
  background: var(--background);
  border-color: var(--text);
}

.delete-modal .cancel-button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}

.search-container {
  margin-bottom: 20px;
}

.search-input {
  width: 100%;
  max-width: 400px;
  padding: 12px 16px;
  border: 1px solid var(--border);
  border-radius: 8px;
  background: var(--surface);
  color: var(--text);
  font-size: 14px;
  outline: none;
  transition: border-color 0.2s ease, box-shadow 0.2s ease;
}

.search-input:focus {
  border-color: var(--primary);
  box-shadow: 0 0 0 3px rgba(99, 102, 241, 0.12);
}

.search-input::placeholder {
  color: var(--text-muted);
}

.heading-actions {
  display: flex;
  align-items: center;
  gap: 16px;
}

.search-container {
  margin-bottom: 0;
}

.loading-state {
  padding: 48px 20px;
}

.loading-spinner {
  width: 36px;
  height: 36px;
  margin: 0 auto 16px;
  border: 4px solid var(--border);
  border-top-color: var(--primary);
  border-radius: 50%;
  animation: spin 0.8s linear infinite;
}

@keyframes spin {
  to {
    transform: rotate(360deg);
  }
}
</style>
