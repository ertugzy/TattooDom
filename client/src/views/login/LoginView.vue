now
<script setup lang="ts">
import { ref } from 'vue'
 
const email = ref('')
const password = ref('')
const message = ref('')
 
async function login() {
  try {
    const response = await fetch('/api/auth/login?useCookies=true', {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ email: email.value, password: password.value }),
    })
    message.value = response.ok ? 'Connexion réussie' : 'Connexion impossible'
  } catch {
    message.value = 'Le serveur ne répond pas'
  }
}
</script>
 
<template>
  <form @submit.prevent="login">
    <h1>Connexion</h1>
    <input v-model="email" type="email" placeholder="Courriel" required />
    <input v-model="password" type="password" placeholder="Mot de passe" required />
    <button type="submit">Se connecter</button>
    <p>{{ message }}</p>
  </form>
</template>