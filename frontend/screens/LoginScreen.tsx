    import React, {useState} from 'react';
    import{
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
    } from 'react-native'
    import authService from '../services/authService';
    import type {LoginRequest} from '../types/auth.types';
    import { router } from "expo-router";
    import Index from '@/app/(tabs)';

    interface LoginScreenProps{
        onNavigateToRegister: () => void;
        onNavigateToHome: () => void;
    }
   

    export default function LoginScreen({onNavigateToRegister,onNavigateToHome} : LoginScreenProps){

        const [email, setEmail] = useState('');
        const [password, setPassword] = useState('');
        const [loading, setLoading] = useState(false);


        // Login proccess need to be handled.
        // Validation on login screen
        const handleLogin = async () =>{
            if(!email || !password){
                Alert.alert('Hata, Lütfen tüm alanları doldurun.')
                return;
            }

            if(!email.includes('@')){
                Alert.alert('Hata', 'Geçerli bir email adresi girin.');
                return
            }

            // Start Loading...
            setLoading(true);

            try{
                const credentials : LoginRequest = {
                    email,
                    password,
                    rememberMe : true,
                };
                const response = await authService.login(credentials);

                Alert.alert(
                    'Başarılı',
                    'Hoş Geldiniz',
                    [
                    {
                            text : 'Tamam',
                            onPress : () => {
                            console.log('User logged in', response.user);
                            onNavigateToHome();
                            },
                        },
                    ]
                );
            }catch(error : any){
                Alert.alert(
                    'Giriş Başarısız',
                    error.message || 'Bir Hata Oluştu'
                );
            }
            finally {
                setLoading(false);
            }
        };

        // For UI

        return(
        <KeyboardAvoidingView
            style={styles.container}
            behavior={Platform.OS === 'ios' ? 'padding' : 'height'}
            >
                <ScrollView
                contentContainerStyle={styles.scrollContent}
                keyboardShouldPersistTaps='handled'
                >
                <View style = {styles.header}>
                    <Text style = {styles.logo}>
                        <Image 
                            source={require("../assets/images/wellnessTracerLogo.png")}
                            style={{ width : 140, height : 140}}
                            resizeMode='contain'
                        ></Image>
                    </Text>
                    <Text style = {styles.title}>Wellness Tracer</Text>
                    <Text style = {styles.subtitle}>+Yaşamının Takipçisi+</Text>
                </View>

                <View style = {styles.form}>
                    <View style = {styles.inputContainer}>
                        <Text style = {styles.label}></Text>
                    <TextInput
                        style = {styles.input}
                        placeholder='example@gmail.com'
                        placeholderTextColor='#999'
                        value = {email}
                        onChangeText={setEmail}
                        keyboardType='email-address'
                        autoCapitalize='none'
                        autoComplete='email'
                        editable={!loading}>
                    </TextInput>
                    </View>
                    <View style = {styles.inputContainer}>
                        <Text style = {styles.label}>Şifre</Text>
                        <TextInput
                        style = {styles.input}
                        placeholder='**********'
                        placeholderTextColor = "#999"
                        value={password}
                        onChangeText={setPassword}
                        secureTextEntry
                        autoCapitalize='none'
                        editable={!loading}
                        ></TextInput>
                    </View>
                    <TouchableOpacity
                        style={[
                            styles.loginButton,
                            loading && styles.loginButtonDisabled,
                        ]}
                        onPress={handleLogin}
                        disabled={loading}>
                        
                        {loading ? (
                            <ActivityIndicator color="#FFF"/>

                        ) : (
                            <Text style={styles.loginButtonText}>GİRİŞ YAP</Text>
                        )}
                    </TouchableOpacity>
                <View style={styles.registerContainer}>
                    <Text style = {styles.registerText}>Hesabınız yok mu?</Text>
                    <TouchableOpacity onPress = {onNavigateToRegister} disabled={loading}>
                        <Text style={styles.registerLink}>KAYDOL</Text>
                    </TouchableOpacity>
                </View>           
            </View>
        </ScrollView>
    </KeyboardAvoidingView>
        );
    }

    const styles = StyleSheet.create({
        container: {
            flex : 1,
            backgroundColor : '#F8F9FA',

        },
        scrollContent: {
            flexGrow: 1,
            justifyContent : 'center',
            padding : 24,
        },
        header : {
            alignItems:'center',
            marginBottom : 48,
        },

        logo: {
            fontSize : 64,
            marginBottom : 16,
        },
        title: {
        fontSize: 32,
        fontWeight: 'bold',
        color: '#2C3E50',
        marginBottom: 8,
        },
        subtitle: {
            fontSize: 16,
            color: '#7F8C8D',
        },
        form: {
            width: '100%',
        },
        inputContainer: {
            marginBottom: 20,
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
        loginButton: {
            backgroundColor: '#3498DB',
            borderRadius: 12,
            padding: 16,
            alignItems: 'center',
            marginTop: 8,
            shadowColor: '#3498DB',
            shadowOffset: { width: 0, height: 4 },
            shadowOpacity: 0.3,
            shadowRadius: 8,
            elevation: 4,
        },
        loginButtonDisabled: {
            backgroundColor: '#BDC3C7',
            shadowOpacity: 0,
        },
        loginButtonText: {
            color: '#FFF',
            fontSize: 16,
            fontWeight: 'bold',
        },
        registerContainer: {
            flexDirection: 'row',
            justifyContent: 'center',
            marginTop: 24,
        },
        registerText: {
            fontSize: 14,
            color: '#7F8C8D',
        },
        registerLink: {
            fontSize: 14,
            fontWeight: 'bold',
            color: '#3498DB',
        },


    })

