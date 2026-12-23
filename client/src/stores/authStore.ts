import { defineStore } from "pinia";
import * as authService from "@/services/authService";
import { ref, computed } from "vue";

export const useAuthStore = defineStore("auth", () => {
  const email = ref<string | null>(null);
  const estConnecte = computed(() => email.value !== null);

  async function chargerUtilisateur(): Promise<void> {
    email.value = await authService.getCurrentUser();
  }

  async function login(
    emailSaisi: string,
    motDePasse: string,
  ): Promise<boolean> {
    const reussi = await authService.login(emailSaisi, motDePasse);
    if (!reussi) {
      return false;
    }
    await chargerUtilisateur();
    return estConnecte.value;
  }

  async function logout(): Promise<void> {
    const reussi = await authService.logout();
    if (reussi) {
      email.value = null;
    }
  }

  return { email, estConnecte, chargerUtilisateur, login, logout };
});
