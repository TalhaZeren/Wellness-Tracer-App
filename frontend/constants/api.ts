export const API_BASE_URL = "http://10.11.12.42:5000/api"

export const API_ENDPOINTS = {

    AUTH :{
        REGISTER: 'Auth/register',
        LOGIN: 'Auth/login',
        ME: 'Auth/me',
        LOGOUT: 'Auth/logout'
    },
    WATER_INTAKE:{
        BASE: '/WaterIntake',
        TODAY: '/WaterIntake/today'
    }
}