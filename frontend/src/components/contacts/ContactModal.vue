<script setup lang="ts">
import { reactive, watch } from 'vue'
import type { Contact, ContactRequest } from '../../types/Contact'

const props = defineProps<{
    isOpen: boolean
    loading?: boolean
    errorMessage?: string
    contact?: Contact | null
}>()

const emit = defineEmits<{
    close: []
    save: [contact: ContactRequest]
}>()

const form = reactive<ContactRequest>({
    name: '',
    email: '',
    phone: '',
})

watch(
    () => [props.isOpen, props.contact] as const,
    ([isOpen, contact]) => {
        if (isOpen) {
            form.name = contact?.name ?? ''
            form.email = contact?.email ?? ''
            form.phone = contact?.phone ?? ''
        }
    },
)

function handleSubmit() {
    emit('save', {
        name: form.name.trim(),
        email: form.email.trim(),
        phone: form.phone.trim(),
    })
}
</script>

<template>
    <div v-if="isOpen" class="modal-overlay" @click.self="emit('close')">
        <section class="modal" role="dialog" aria-modal="true" aria-labelledby="modal-title">
            <header class="modal-header">
                <div>
                    <h2 id="modal-title">
                        {{ contact ? 'Editar contato' : 'Novo contato' }}
                    </h2>

                    <p>
                        {{ contact ? 'Atualize os dados do contato.' : 'Preencha os dados para adicionar um contato.' }}
                    </p>
                </div>

                <button type="button" class="close-button" aria-label="Fechar modal" @click="emit('close')">
                    ×
                </button>
            </header>

            <form @submit.prevent="handleSubmit">
                <div v-if="errorMessage" class="modal-error dark-error" role="alert">
                    {{ errorMessage }}
                </div>

                <div class="form-group">
                    <label for="contact-name">Nome completo</label>
                    <input id="contact-name" v-model="form.name" type="text" placeholder="Ex.: João Silva"
                        maxlength="100" required />
                </div>

                <div class="form-group">
                    <label for="contact-email">E-mail</label>
                    <input id="contact-email" v-model="form.email" type="email" placeholder="Ex.: joao@email.com"
                        maxlength="254" required />
                </div>

                <div class="form-group">
                    <label for="contact-phone">Telefone</label>
                    <input id="contact-phone" v-model="form.phone" type="tel" placeholder="Ex.: 19999999999"
                        maxlength="30" required />
                </div>

                <footer class="modal-footer">
                    <button type="button" class="cancel-button" @click="emit('close')">
                        Cancelar
                    </button>

                    <button type="submit" class="save-button" :disabled="loading">
                        {{ loading ? 'Salvando...' : contact ? 'Salvar alterações' : 'Salvar contato' }}
                    </button>
                </footer>
            </form>
        </section>
    </div>
</template>

<style scoped>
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

.modal {
    width: 100%;
    max-width: 480px;
    padding: 26px;
    border: 1px solid var(--border);
    border-radius: 14px;
    background: var(--surface);
    color: var(--text);
    box-shadow: 0 20px 60px rgba(0, 0, 0, 0.2);
}

.modal-header {
    display: flex;
    justify-content: space-between;
    align-items: flex-start;
    margin-bottom: 26px;
}

.modal-header h2 {
    margin: 0 0 7px;
    font-size: 20px;
}

.modal-header p {
    margin: 0;
    color: var(--text-muted);
    font-size: 13px;
}

.modal-error {
    margin-bottom: 20px;
    padding: 12px 14px;
    border-radius: 8px;
    background: #fee2e2;
    color: #991b1b;
    font-size: 13px;
    line-height: 1.5;
}

/* .modal-error {
  margin-bottom: 20px;
  padding: 12px 14px;
  border-radius: 8px;
  background: #fee2e2;
  color: #991b1b;
  font-size: 13px;
  line-height: 1.5;
}

:global(.app-shell[data-theme='dark']) .modal-error {
  background: #451f26;
  color: #fca5a5;
} */

.close-button {
    border: none;
    background: transparent;
    color: var(--text-muted);
    font-size: 27px;
    cursor: pointer;
}

.form-group {
    display: flex;
    flex-direction: column;
    gap: 8px;
    margin-bottom: 19px;
}

.form-group label {
    font-size: 13px;
    font-weight: 600;
}

.form-group input {
    width: 100%;
    padding: 12px;
    border: 1px solid var(--border);
    border-radius: 8px;
    outline: none;
    background: var(--background);
    color: var(--text);
    font: inherit;
    font-size: 13px;
}

.form-group input:focus {
    border-color: var(--primary);
    box-shadow: 0 0 0 3px rgba(66, 99, 235, 0.12);
}

.form-group input::placeholder {
    color: var(--text-muted);
}

.modal-footer {
    display: flex;
    justify-content: flex-end;
    gap: 10px;
    margin-top: 28px;
}

.cancel-button,
.save-button {
    padding: 11px 16px;
    border-radius: 8px;
    font-size: 13px;
    font-weight: 600;
    cursor: pointer;
}

.cancel-button {
    border: 1px solid var(--border);
    background: var(--surface);
    color: var(--text);
}

.save-button {
    border: none;
    background: var(--primary);
    color: white;
}

.save-button:hover:not(:disabled) {
    background: var(--primary-hover);
}

.save-button:disabled {
    opacity: 0.6;
    cursor: not-allowed;
}
</style>
