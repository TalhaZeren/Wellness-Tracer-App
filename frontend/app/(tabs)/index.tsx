import React, { useState, useEffect } from 'react';
import { View, ActivityIndicator, StyleSheet } from 'react-native';
import authService from '@/services/authService';
import LoginScreen from '@/screens/LoginScreen';
import RegisterScreen from '@/screens/RegisterScreen';
import HomeScreen from '@/screens/HomeScreen';


type Screen = 'login' | 'register' | 'home'

export default function Index(){
  const [currentScreen, setCurrentScreen] = useState<Screen>('login');
  const [isCheckingAuth, setIsCheckingAuth] = useState(true);

  useEffect(() => {
    checkAuthentication();
  }, []);

  const checkAuthentication = async () => {
    try {
      const isAuthenticated = await authService.isAuthenticated();
   
      if(isAuthenticated){
        setCurrentScreen('home');
      }
      }catch (error){
        console.error('Auth check error:', error);
      }finally{
        setIsCheckingAuth(false);
      }
    };
    
  if(isCheckingAuth) {
    return(
      <View style = {styles.loadingContainer}>
        <ActivityIndicator size = "large" color = "#3498DB"/>
      </View>
    );
  }

  if (currentScreen === "login") {
  return (
    <LoginScreen
      onNavigateToRegister={() => setCurrentScreen("register")}
      onNavigateToHome={() => setCurrentScreen("home")}
    />
  );
}

  if (currentScreen === 'register'){
    return ( 
      <RegisterScreen onNavigateToLogin={() => setCurrentScreen('login')}/>
    );
  }
  if (currentScreen === 'home'){
    return(
      <HomeScreen
      onLogout={() => setCurrentScreen('login')}/>
    );
  }
  return null;
  }

const styles = StyleSheet.create({
  loadingContainer: {
    flex: 1,
    justifyContent: 'center',
    alignItems: 'center',
    backgroundColor: '#F8F9FA',
  },
});