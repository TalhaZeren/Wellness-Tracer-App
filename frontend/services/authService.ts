import AsyncStorage from '@react-native-async-storage/async-storage'; 
import { API_BASE_URL, API_ENDPOINTS } from '../constants/api';
import type { LoginRequest,AuthResponse, RegisterRequest, User } from '../types/auth.types';


const TOKEN_KEY = '@wellness_token';


async function safeReadJson(res: Response) {
  const raw = await res.text();
  try {
    return raw ? JSON.parse(raw) : null;
  } catch {
    return { message: raw }; // JSON değilse text'i message gibi taşı
  }
}

class AuthService {
                        // For Login 
    async login(credentials : LoginRequest): Promise<AuthResponse> {
        try {
            const url = `${API_BASE_URL}${API_ENDPOINTS.AUTH.LOGIN}`;
                const response = await fetch(url, {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(credentials),
            });
            // Convert the response to DTO 

            const data = await safeReadJson(response);
            
            //Check if there is error or not
            if (!response.ok){
                throw new Error(data.message || 'Giriş başarısız.');
            }
            await this.saveToken(data.token)
            return data as AuthResponse;
            }
            catch (error){
            console.error('Login error:', error);
            throw error;
        }
    }

        async register(userData : RegisterRequest) : Promise<AuthResponse>
        {
            try {
                const url = `${API_BASE_URL}${API_ENDPOINTS.AUTH.REGISTER}`;
                const response = await fetch(url, {
                method: "POST",
                headers: { "Content-Type": "application/json" },
                body: JSON.stringify(userData),
                }
                );
                const data = await safeReadJson(response)

                if (!response.ok){
                    throw new Error(data.message || 'Kayıt başarısız');
                }
                await this.saveToken(data.token);
                return data;
            }
            catch(error){
                console.error('Register Error:', error);
                throw error;
            }
        }
                    // For getting user Info

        async getCurrentUser(): Promise<User>{

            try {
                const token = await this.getToken();

                if(!token){
                    throw new Error('Token bulunamadı.');
                }
               const url = `${API_BASE_URL}${API_ENDPOINTS.AUTH.ME}`;
                const response = await fetch(url, {
                    method: "GET",
                    headers: {
                    "Content-Type": "application/json",
                    Authorization: `Bearer ${token}`,
                    },
                });
                const data = await safeReadJson(response);
            if(!response.ok){
                throw new Error(data?.message || 'Kullanıcı bilgisi alınamado.');
            }
                return data;
        }
        catch(error){
            console.error('Get Current User Error:',error);
            throw error;
    }
}
    
    async logout(): Promise<void>{
        try{
            // Token need to be deleted.
            await AsyncStorage.removeItem(TOKEN_KEY);
        }
        catch(error){
            console.error('Logout Error:', error);
            throw error;
        }
    }
        // to be able to manage token 
        async saveToken (token : string) : Promise<void>{
        try {
            await AsyncStorage.setItem(TOKEN_KEY, token);
        }catch(error){
            console.error('Save Token Error:', error);
            throw error;
        }
           

}
        async getToken(): Promise<string | null> {
        
            try {
                return await AsyncStorage.getItem(TOKEN_KEY);
            }catch(error){
                console.error('Get Token Error:', error);
                return null;
            }         
        }

        async isAuthenticated(): Promise<boolean>{
            const token = await this.getToken();
            return token !== null;
        }
}
export default new AuthService();
    