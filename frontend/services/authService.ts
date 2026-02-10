import AsyncStorage from '@react-native-async-storage/async-storage'; 
import { API_BASE_URL, API_ENDPOINTS } from '../constants/api';
import type { LoginRequest,AuthResponse, RegisterRequest, User } from '../types/auth.types';


const TOKEN_KEY = '@wellness_token';

class AuthService {
                        // For Login 
    async login(credentials : LoginRequest): Promise<AuthResponse> {
        try {
            const response = await fetch (
                '${API_BASE_URL}${API_ENDPOINTS.AUTH.LOGIN}',
                {
                    method : 'POST',
                    headers :{
                        'Content-Type' :'application/json',
                    },
                    body : JSON.stringify(credentials),
                }
            );
            // Convert the response to DTO 

            const data = await response.json();
            
            //Check if there is error or not
            if (!response.ok){
                throw new Error(data.message || 'Giriş başarısız.');
            }
            await this.saveToken(data.token)
            return data;

            }
            catch(error){
                console.error('Login Error:', error);
                throw error;
            }

                
    }

        async register(userData : RegisterRequest) : Promise<AuthResponse>
        {
            try {
                const response = await fetch(
                    '${API_BASE_URL}${API_ENDPOINTS.AUTH.REGISTER',
                    {
                        method : 'POST',
                        headers : {
                          'Content-Type' : 'application/json'
                        },
                        body: JSON.stringify(userData),
                    }
                );
                const data = await response.json();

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
                const response = await fetch(
                    '${API_BASE_URL}${API_ENDPOINTS.AUTH.ME}',
                    {
                        method : 'GET',
                        headers : {
                            'Content-Type' : 'application/json',
                            'Authorization' : 'Bearer ${token}',
                        },
                    }
                );
                const data = await response.json();
            if(!response.ok){
                throw new Error(data.message || 'Kullanıcı bilgisi alınamado.');
            }
                return data;
        }
        catch(error){
            console.error('Get Current User Error:',error);
            throw error;
    }
}
    
    async logut(): Promise<void>{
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
    