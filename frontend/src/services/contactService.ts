
import api from './api'
import type { Contact, ContactRequest } from '../types/Contact'

const contactService = {
  async getAll(): Promise<Contact[]> {
    const response = await api.get<Contact[]>('/Contacts')
    return response.data
  },

  async getById(id: string): Promise<Contact> {
    const response = await api.get<Contact>(`/Contacts/${id}`)
    return response.data
  },

  async create(contact: ContactRequest): Promise<Contact> {
    const response = await api.post<Contact>('/Contacts', contact)
    return response.data
  },

  async update(id: string, contact: ContactRequest): Promise<Contact> {
    const response = await api.put<Contact>(`/Contacts/${id}`, contact)
    return response.data
  },

  async delete(id: string): Promise<void> {
    await api.delete(`/Contacts/${id}`)
  },
}

export default contactService
