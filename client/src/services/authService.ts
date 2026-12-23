import { api } from "./api";

export async function login(emailSaisi: string, passwordSaisi: string): Promise<boolean> {
  try {
    await api.post("/auth/login", { email: emailSaisi, password: passwordSaisi });
    return true;
  } catch {
    return false;
  }
}

export async function getCurrentUser(): Promise<string | null> {
  try {
    const response = await api.get("/auth/me");
    return response.data.email;
  } catch {
    return null;
  }
}

export async function logout(): Promise<boolean> {
  try {
    await api.post("/auth/logout");
    return true;
  } catch {
    return false;
  }
}
