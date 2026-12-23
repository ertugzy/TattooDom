import { api } from "./api";

export async function login(email: string, password: string): Promise<boolean> {
  try {
    await api.post("/auth/login", { email: email, password: password });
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
