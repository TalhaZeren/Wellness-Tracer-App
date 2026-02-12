import React, {useState} from 'react';
import {
    View,
    Text,
    TextInput,
    TouchableOpacity,
    StyleSheet,
    Alert,
    ActivityIndicator,
    KeyboardAvoidingView,
    Platform,
    ScrollView,
    Image,
} from 'react-native';
import authService from '../services/authService';
import type { RegisterRequest } from '../types/auth.types';
import { router } from "expo-router";
import Index from '@/app/(tabs)';

// it gonna be le.
interface RegisterScreenProps {
    onNavigateToLogin: () => void;
}

export default function RegisterScreen({onNavigateToLogin} : RegisterScreenProps){
    
    // Our State
    const [firstName, setFirstName] = useState('');
    const [lastName, setLastName ] = useState('');
    const [email, setEmail ] = useState('');
    const [userName, setUserName ] = useState('');
    const [password, setPassword ] = useState('');
    const [confirmPassword, setConfirmPassword ] = useState('');
    const [loading, setLoading ] = useState(false);

    const handleRegister = async () =>{
        if(!firstName || !lastName || !email || !userName || !password || !confirmPassword){
            Alert.alert('Hata', 'Lütfen tüm alanları doldurunuz.');
            return;
        }
    
    if (!email.includes('@')) {
        Alert.alert('Hata', 'Geçerli bir e-mail adresi giriniz.')
        return;
    }
    if (password.length < 6){
        Alert.alert('Hata', 'Şifre en az 6 karakter olmalıdır.')
        return;
    }
    if (password !== confirmPassword){
        Alert.alert('Hata', 'Şifreler eşleşmiyor')
        return;
    }

    setLoading(true);

    try {
        const userData: RegisterRequest = {
            firstName,
            lastName,
            email,
            userName,
            password,
            confirmPassword,
        };

        const response  = await authService.register(userData);

        Alert.alert(
            'Başarılı',
            `Kayıt oluşturuldu giriş yapabilirsiniz.`,
            [
                {
                    text: 'Tamam',
                    onPress: () => {
                        console.log('User registered:', userData.firstName + ''+ userData.lastName);
                        onNavigateToLogin();
                        // TODO : it will be direceted to main page.
                    },
                },
            ]
        );
    } catch (error: any){
        Alert.alert('Kayıt Başarısız', error.message || 'Bir hata oluştu');
    }finally{
        setLoading(false);
    }
};

return(
    <KeyboardAvoidingView
    style={styles.container}
    behavior={Platform.OS === 'ios' ? 'padding' : 'height'}
     >
    <ScrollView
        contentContainerStyle={styles.scrollContent}
        keyboardShouldPersistTaps="handled"
    >
            <View
            style={styles.header}>
                <Text style ={styles.logo}>
                    <Image source={require("../assets/images/wellnessTracerLogo.png")}
                    style={{width : 140, height : 140}}
                    resizeMode='contain'
                    ></Image>
                    <Text style={styles.title}>Yeni Hesap</Text>
                    <Text style = {styles.subtitle}>Wellness Tracer'a katılın</Text>
                </Text>
            </View>

            <View style = {styles.form}>
                <View style = {styles.inputContainer}>
                <Text style = {styles.label}>Ad</Text>
                <TextInput
                    style={styles.input}
                    placeholder='Adınız'
                    value={firstName}
                    onChangeText={setFirstName}
                    editable = {!loading}
                ></TextInput>
                </View>
            
                <View style = {styles.inputContainer}>
                <Text style = {styles.label}>Soyad</Text>
                <TextInput
                    style={styles.input}
                    placeholder='Soyadınız'
                    value={lastName}
                    onChangeText={setLastName}
                    editable = {!loading}
                ></TextInput>
                </View>

                <View style = {styles.inputContainer}>
                <Text style = {styles.label}>Mail Adresi</Text>
                <TextInput
                    style={styles.input}
                    placeholder='example@gmail.com'
                    value={email}
                    onChangeText={setEmail}
                    keyboardType='email-address'
                    autoCapitalize='none'
                    editable = {!loading}
                ></TextInput>
                </View>

                <View style = {styles.inputContainer}>
                <Text style = {styles.label}>Kullanıcı Adı</Text>
                <TextInput
                    style={styles.input}
                    placeholder='kullanıcı adını giriniz'
                    value={userName}
                    onChangeText={setUserName}
                    autoCapitalize='none'
                    editable = {!loading}
                ></TextInput>
                </View>

                <View style = {styles.inputContainer}>
                <Text style = {styles.label}>Şifre</Text>
                <TextInput
                    style={styles.input}
                    placeholder='*********'
                    value={password}
                    onChangeText={setPassword}
                    secureTextEntry
                    autoCapitalize='none'
                    editable = {!loading}
                ></TextInput>
                </View>

                <View style = {styles.inputContainer}>
                <Text style = {styles.label}>Şifreyi Onayla</Text>
                <TextInput
                    style={styles.input}
                    placeholder='Adınız'
                    value={confirmPassword}
                    onChangeText={setConfirmPassword}
                    secureTextEntry
                    autoCapitalize='none'
                    editable = {!loading}
                ></TextInput>
                </View>
                <TouchableOpacity
                style = {[styles.registerButton, loading && styles.registerButtonDisabled]}
                onPress={handleRegister}
                disabled={loading}
                >
                {loading ? (
                    <ActivityIndicator color = "#FFF"/>
                ) : (
                    <Text style = {styles.registerButtonText}>KAYDOL</Text>
                )}  
                </TouchableOpacity>

                    <View style={styles.loginContainer}>
                        <Text style = {styles.loginText}>Zaten hesabınız var mı ?</Text>
                        <TouchableOpacity onPress={onNavigateToLogin} disabled ={loading}><Text style = {styles.loginLink}>GİRİŞ YAP</Text>
                        </TouchableOpacity>
                    </View>
                </View>
    </ScrollView>
     </KeyboardAvoidingView>
);
}
const styles = StyleSheet.create({
    container : {
        flex:1,
        backgroundColor : '#F8F9FA'
    },
    scrollContent: {
    flexGrow: 1,
    justifyContent: 'center',
    padding: 24,
  },
  header: {
    alignItems: 'center',
    marginBottom: 32,
  },
  logo: {
    fontSize: 48,
    marginBottom: 12,
  },
  title: {
    fontSize: 28,
    fontWeight: 'bold',
    color: '#2C3E50',
    marginBottom: 8,
  },
  subtitle: {
    fontSize: 14,
    color: '#7F8C8D',
  },
  form: {
    width: '100%',
  },
  inputContainer: {
    marginBottom: 16,
  },
  label: {
    fontSize: 14,
    fontWeight: '600',
    color: '#2C3E50',
    marginBottom: 8,
  },
  input: {
    backgroundColor: '#FFF',
    borderRadius: 12,
    padding: 16,
    fontSize: 16,
    borderWidth: 1,
    borderColor: '#E1E8ED',
  },
  registerButton: {
    backgroundColor: '#27AE60',
    borderRadius: 12,
    padding: 16,
    alignItems: 'center',
    marginTop: 8,
    shadowColor: '#27AE60',
    shadowOffset: { width: 0, height: 4 },
    shadowOpacity: 0.3,
    shadowRadius: 8,
    elevation: 4,
  },
  registerButtonDisabled: {
    backgroundColor: '#BDC3C7',
    shadowOpacity: 0,
  },
  registerButtonText: {
    color: '#FFF',
    fontSize: 16,
    fontWeight: 'bold',
  },
  loginContainer: {
    flexDirection: 'row',
    justifyContent: 'center',
    marginTop: 24,
  },
  loginText: {
    fontSize: 14,
    color: '#7F8C8D',
  },
  loginLink: {
    fontSize: 14,
    fontWeight: 'bold',
    color: '#3498DB',
  },
});

