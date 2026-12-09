import { mount } from "@vue/test-utils";
import { describe, it, expect } from "vitest";
import ContactModal from "../components/contacts/ContactModal.vue";

describe("ContactModal", () => {
  it("deve exibir o título de novo contato", () => {
    const wrapper = mount(ContactModal, {
      props: {
        isOpen: true,
      },
    });

    expect(wrapper.text()).toContain("Novo contato");
  });

  it("deve exibir o título de editar contato", () => {
    const wrapper = mount(ContactModal, {
      props: {
        isOpen: true,
        contact: {
          id: "123",
          name: "João Silva",
          email: "joao@email.com",
          phone: "11999999999",
        },
      },
    });

    expect(wrapper.text()).toContain("Editar contato");
  });

  it("deve preencher os campos com os dados do contato", async () => {
    const wrapper = mount(ContactModal, {
      props: {
        isOpen: false,
        contact: {
          id: "123",
          name: "João Silva",
          email: "joao@email.com",
          phone: "11999999999",
        },
      },
    });

    // Simula a abertura do modal
    await wrapper.setProps({ isOpen: true });

    expect(
      (wrapper.find('input[type="text"]').element as HTMLInputElement).value,
    ).toBe("João Silva");

    expect(
      (wrapper.find('input[type="email"]').element as HTMLInputElement).value,
    ).toBe("joao@email.com");

    expect(
      (wrapper.find('input[type="tel"]').element as HTMLInputElement).value,
    ).toBe("11999999999");
  });

  it("deve emitir os dados ao salvar o formulário", async () => {
    const wrapper = mount(ContactModal, {
      props: {
        isOpen: true,
      },
    });

    await wrapper.find('input[type="text"]').setValue("Maria Silva");
    await wrapper.find('input[type="email"]').setValue("maria@email.com");
    await wrapper.find('input[type="tel"]').setValue("11988887777");

    await wrapper.find("form").trigger("submit");

    expect(wrapper.emitted("save")).toBeTruthy();

    expect(wrapper.emitted("save")?.[0]).toEqual([
      {
        name: "Maria Silva",
        email: "maria@email.com",
        phone: "11988887777",
      },
    ]);
  });

  it("deve remover espaços desnecessários antes de salvar", async () => {
    const wrapper = mount(ContactModal, {
      props: {
        isOpen: true,
      },
    });

    await wrapper.find('input[type="text"]').setValue("  Maria Silva  ");
    await wrapper.find('input[type="email"]').setValue("  maria@email.com  ");
    await wrapper.find('input[type="tel"]').setValue("  11988887777  ");

    await wrapper.find("form").trigger("submit");

    expect(wrapper.emitted("save")?.[0]).toEqual([
      {
        name: "Maria Silva",
        email: "maria@email.com",
        phone: "11988887777",
      },
    ]);
  });

  it("deve emitir o evento close ao cancelar", async () => {
    const wrapper = mount(ContactModal, {
      props: {
        isOpen: true,
      },
    });

    await wrapper.find('button[type="button"]').trigger("click");

    expect(wrapper.emitted("close")).toBeTruthy();
  });

  it("deve exibir o estado de carregamento ao salvar", () => {
    const wrapper = mount(ContactModal, {
      props: {
        isOpen: true,
        loading: true,
      },
    });

    const saveButton = wrapper.find('button[type="submit"]');

    expect(saveButton.text()).toContain("Salvando...");
    expect((saveButton.element as HTMLButtonElement).disabled).toBe(true);
  });

  it("deve exibir uma mensagem de erro", () => {
    const wrapper = mount(ContactModal, {
      props: {
        isOpen: true,
        errorMessage: "Este e-mail já está cadastrado.",
      },
    });

    expect(wrapper.text()).toContain("Este e-mail já está cadastrado.");
  });
});
