now
<script setup lang="ts">
import { ref } from "vue";
import { useAuthStore } from "@/stores/authStore";

const email = ref("");
const motDePasse = ref("");
const erreur = ref("");
const auth = useAuthStore();

async function seConnecter() {
  erreur.value = "";

  const reussi = await auth.login(email.value, motDePasse.value);

  if (!reussi) {
    erreur.value = "Courriel ou mot de passe incorrect.";
  }
}

async function seDeconnecter() {
  await auth.logout();
}
</script>

<template>
  <form @submit.prevent="seConnecter">
    <h1>Connexion</h1>
    <input v-model="email" type="email" placeholder="Courriel" required />
    <input
      v-model="motDePasse"
      type="password"
      placeholder="Mot de passe"
      required
    />
    <button type="submit">Se connecter</button>
    <button type="button" @click="seDeconnecter">Se déconnecter</button>
    <p>{{ erreur }}</p>
    <p v-if="auth.estConnecte">Vous êtes connecté.</p>
    <p v-else>Statut: Déconnecté</p>
  </form>
</template>
