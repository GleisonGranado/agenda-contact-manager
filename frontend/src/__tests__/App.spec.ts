import { mount, flushPromises } from "@vue/test-utils";
import { describe, it, expect, vi, beforeEach } from "vitest";
import App from "../App.vue";
import contactService from "../services/contactService";
import type { Contact } from "../types/Contact";

vi.mock("../services/contactService", () => ({
  default: {
    getAll: vi.fn(),
    getById: vi.fn(),
    create: vi.fn(),
    update: vi.fn(),
    delete: vi.fn(),
  },
}));

describe("App", () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it("deve exibir os contatos retornados pelo serviço", async () => {
    const mockContacts: Contact[] = [
      {
        id: "1",
        name: "João Silva",
        email: "joao@email.com",
        phone: "11999999999",
      },
      {
        id: "2",
        name: "Maria Souza",
        email: "maria@email.com",
        phone: "11988887777",
      },
    ];

    vi.mocked(contactService.getAll).mockResolvedValue(mockContacts);

    const wrapper = mount(App);

    await flushPromises();

    expect(wrapper.text()).toContain("João Silva");
    expect(wrapper.text()).toContain("Maria Souza");
    expect(wrapper.text()).toContain("joao@email.com");
    expect(wrapper.text()).toContain("maria@email.com");
  });

  it("deve exibir uma mensagem quando não existem contatos", async () => {
    vi.mocked(contactService.getAll).mockResolvedValue([]);

    const wrapper = mount(App);

    await flushPromises();

    expect(wrapper.text()).toContain("Nenhum contato por enquanto");
    expect(wrapper.text()).toContain(
      "Quando você cadastrar contatos, eles aparecerão nesta área.",
    );
  });

  it("deve filtrar contatos pelo nome", async () => {
    const mockContacts: Contact[] = [
      {
        id: "1",
        name: "João Silva",
        email: "joao@email.com",
        phone: "11999999999",
      },
      {
        id: "2",
        name: "Maria Souza",
        email: "maria@email.com",
        phone: "11988887777",
      },
    ];

    vi.mocked(contactService.getAll).mockResolvedValue(mockContacts);

    const wrapper = mount(App);

    await flushPromises();

    await wrapper.find(".search-input").setValue("João");

    const rows = wrapper.findAll("tbody tr");

    expect(rows).toHaveLength(1);
    expect(rows[0].text()).toContain("João Silva");
    expect(wrapper.text()).not.toContain("Maria Souza");
  });

  it("deve filtrar contatos pelo email", async () => {
    const mockContacts: Contact[] = [
      {
        id: "1",
        name: "João Silva",
        email: "joao@email.com",
        phone: "11999999999",
      },
      {
        id: "2",
        name: "Maria Souza",
        email: "maria@email.com",
        phone: "11988887777",
      },
    ];

    vi.mocked(contactService.getAll).mockResolvedValue(mockContacts);

    const wrapper = mount(App);

    await flushPromises();

    await wrapper.find(".search-input").setValue("maria@email");

    const rows = wrapper.findAll("tbody tr");

    expect(rows).toHaveLength(1);
    expect(rows[0].text()).toContain("Maria Souza");
    expect(wrapper.text()).not.toContain("João Silva");
  });

  it("deve abrir o modal ao clicar em Novo contato", async () => {
    vi.mocked(contactService.getAll).mockResolvedValue([]);

    const wrapper = mount(App);

    await flushPromises();

    await wrapper.find(".add-button").trigger("click");

    expect(wrapper.text()).toContain("Novo contato");
    expect(wrapper.find('[role="dialog"]').exists()).toBe(true);
  });

  it("deve abrir o modal de edição com os dados do contato", async () => {
    const mockContacts: Contact[] = [
      {
        id: "1",
        name: "João Silva",
        email: "joao@email.com",
        phone: "11999999999",
      },
    ];

    vi.mocked(contactService.getAll).mockResolvedValue(mockContacts);

    const wrapper = mount(App);

    await flushPromises();

    await wrapper.find(".edit-button").trigger("click");

    expect(wrapper.text()).toContain("Editar contato");

    const inputs = wrapper.findAll("input");

    expect((inputs[1].element as HTMLInputElement).value).toBe("João Silva");
    expect((inputs[2].element as HTMLInputElement).value).toBe(
      "joao@email.com",
    );
    expect((inputs[3].element as HTMLInputElement).value).toBe("11999999999");
  });

  it("deve abrir a confirmação ao clicar em excluir", async () => {
    const mockContacts: Contact[] = [
      {
        id: "1",
        name: "João Silva",
        email: "joao@email.com",
        phone: "11999999999",
      },
    ];

    vi.mocked(contactService.getAll).mockResolvedValue(mockContacts);

    const wrapper = mount(App);

    await flushPromises();

    await wrapper.find(".delete-button").trigger("click");

    expect(wrapper.text()).toContain("Excluir contato?");
    expect(wrapper.text()).toContain("João Silva");
    expect(wrapper.find(".confirm-delete-button").exists()).toBe(true);
  });

  it("deve excluir o contato e atualizar a lista", async () => {
    const mockContacts: Contact[] = [
      {
        id: "1",
        name: "João Silva",
        email: "joao@email.com",
        phone: "11999999999",
      },
    ];

    vi.mocked(contactService.getAll)
      .mockResolvedValueOnce(mockContacts)
      .mockResolvedValueOnce([]);

    vi.mocked(contactService.delete).mockResolvedValue(undefined);

    const wrapper = mount(App);

    await flushPromises();

    await wrapper.find(".delete-button").trigger("click");

    await wrapper.find(".confirm-delete-button").trigger("click");

    await flushPromises();

    expect(contactService.delete).toHaveBeenCalledWith("1");
    expect(contactService.getAll).toHaveBeenCalledTimes(2);
    expect(wrapper.text()).not.toContain("João Silva");
    expect(wrapper.text()).toContain("Contato excluído com sucesso!");
  });

  it("deve cadastrar um novo contato", async () => {
    vi.mocked(contactService.getAll)
      .mockResolvedValueOnce([])
      .mockResolvedValueOnce([
        {
          id: "1",
          name: "Carlos Silva",
          email: "carlos@email.com",
          phone: "11999999999",
        },
      ]);

    vi.mocked(contactService.create).mockResolvedValue({
      id: "1",
      name: "Carlos Silva",
      email: "carlos@email.com",
      phone: "11999999999",
    });

    const wrapper = mount(App);

    await flushPromises();

    await wrapper.find(".add-button").trigger("click");

    const inputs = wrapper.findAll("input");

    await inputs[1].setValue("Carlos Silva");
    await inputs[2].setValue("carlos@email.com");
    await inputs[3].setValue("11999999999");

    await wrapper.find("form").trigger("submit");

    await flushPromises();

    expect(contactService.create).toHaveBeenCalledWith({
      name: "Carlos Silva",
      email: "carlos@email.com",
      phone: "11999999999",
    });

    expect(wrapper.text()).toContain("Carlos Silva");
    expect(wrapper.text()).toContain("Contato cadastrado com sucesso!");
  });

  it("deve atualizar um contato existente", async () => {
    const mockContact: Contact = {
      id: "1",
      name: "João Silva",
      email: "joao@email.com",
      phone: "11999999999",
    };

    const updatedContact: Contact = {
      id: "1",
      name: "João Santos",
      email: "joao.santos@email.com",
      phone: "11988887777",
    };

    vi.mocked(contactService.getAll)
      .mockResolvedValueOnce([mockContact])
      .mockResolvedValueOnce([updatedContact]);

    vi.mocked(contactService.update).mockResolvedValue(updatedContact);

    const wrapper = mount(App);

    await flushPromises();

    await wrapper.find(".edit-button").trigger("click");

    const inputs = wrapper.findAll("input");

    await inputs[1].setValue("João Santos");
    await inputs[2].setValue("joao.santos@email.com");
    await inputs[3].setValue("11988887777");

    await wrapper.find("form").trigger("submit");

    await flushPromises();

    expect(contactService.update).toHaveBeenCalledWith("1", {
      name: "João Santos",
      email: "joao.santos@email.com",
      phone: "11988887777",
    });

    expect(wrapper.text()).toContain("João Santos");
    expect(wrapper.text()).toContain("Contato atualizado com sucesso!");
  });

  it("deve exibir uma mensagem de erro quando falhar ao carregar contatos", async () => {
    vi.mocked(contactService.getAll).mockRejectedValue(
      new Error("Erro de conexão"),
    );

    const wrapper = mount(App);

    await flushPromises();

    expect(wrapper.text()).toContain("Não foi possível carregar os contatos.");

    expect(wrapper.text()).toContain("Tentar novamente");
  });

  it("deve carregar os contatos novamente ao clicar em tentar novamente", async () => {
    const mockContacts: Contact[] = [
      {
        id: "1",
        name: "João Silva",
        email: "joao@email.com",
        phone: "11999999999",
      },
    ];

    vi.mocked(contactService.getAll)
      .mockRejectedValueOnce(new Error("Erro de conexão"))
      .mockResolvedValueOnce(mockContacts);

    const wrapper = mount(App);

    await flushPromises();

    expect(wrapper.text()).toContain("Não foi possível carregar os contatos.");

    const retryButton = wrapper
      .findAll(".add-button")
      .find((button) => button.text().includes("Tentar novamente"));

    expect(retryButton).toBeDefined();

    await retryButton!.trigger("click");

    await flushPromises();

    expect(wrapper.text()).toContain("João Silva");
    expect(contactService.getAll).toHaveBeenCalledTimes(2);
  });
});
