<template>
  <div class="container d-flex justify-content-center align-items-center vh-100">
    <div class="login-card">
      <h3 class="login-title">ĐĂNG NHẬP HỆ THỐNG</h3>
      <form @submit.prevent="handleLogin">
        <div class="mb-3">
          <label class="form-label">Tên đăng nhập</label>
          <div class="input-group">
            <span class="input-group-text">
              <i class="bi bi-person"></i>
            </span>
            <input v-model="form.username" type="text" class="form-control" placeholder="Nhập tài khoản..." required />
          </div>
        </div>
        <div class="mb-3">
          <label class="form-label">Mật khẩu</label>
          <div class="input-group">
            <span class="input-group-text">
              <i class="bi bi-lock"></i>
            </span>
            <input v-model="form.password" type="password" class="form-control" placeholder="Nhập mật khẩu..." required />
          </div>
        </div>
        <div v-if="errorMsg" class="alert alert-danger py-2 small">
          {{ errorMsg }}
        </div>
        <button type="submit" class="btn-login" :disabled="loading">
          <span v-if="loading" class="loading-spinner"></span>
          {{ loading ? "ĐANG ĐĂNG NHẬP..." : "ĐĂNG NHẬP" }}
        </button>
      </form>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '@/stores/auth'
import axios from '@/utils/axios'

const router = useRouter()
const authStore = useAuthStore()

const form = ref({
  username: '',
  password: ''
})
const errorMsg = ref('')
const loading = ref(false)

const handleLogin = async () => {
  loading.value = true
  errorMsg.value = ''
  
  try {
    const response = await axios.post('/Auth/login', {
      Username: form.value.username.trim(),
      Password: form.value.password // Gửi mật khẩu plain text
    })

    authStore.setLogin(response.data)
    
    switch (response.data.role) {
      case 'Admin':
        router.push('/admin')
        break
      case 'Lecturer':
        router.push('/lecturer/dashboard')
        break
      case 'Student':
        router.push('/student/dashboard')
        break
      default:
        router.push('/')
        break
    }
  } catch (error) {
    errorMsg.value = error.response?.data?.message || 'Tên đăng nhập hoặc mật khẩu không chính xác.'
    console.error(error)
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
.login-card {
  width: 400px;
  padding: 24px;
  border-radius: 12px;
  background: #FFFFFF;
  box-shadow: 0 4px 15px rgba(32, 59, 61, 0.15);
}

.login-title {
  margin-bottom: 24px;
  text-align: center;
  color: #36A8A8;
  font-weight: bold;
}

.form-label {
  font-weight: 600;
  color: #263238;
}

.btn-login {
  width: 100%;
  margin-top: 8px;
  padding: 10px;
  background: #36A8A8;
  color: white;
  border: none;
  border-radius: 8px;
  font-size: 16px;
  font-weight: bold;
  cursor: pointer;
  display: flex;
  justify-content: center;
  align-items: center;
  gap: 8px;
  transition: .25s;
}

.btn-login:hover:not(:disabled) {
  background: #258989;
  transform: translateY(-1px);
}

.btn-login:disabled {
  opacity: .7;
  cursor: not-allowed;
}

.loading-spinner {
  width: 16px;
  height: 16px;
  border: 2px solid rgba(255, 255, 255, .35);
  border-top: 2px solid white;
  border-radius: 50%;
  animation: spin 1s linear infinite;
}

@keyframes spin {
  from {
    transform: rotate(0deg);
  }
  to {
    transform: rotate(360deg);
  }
}
</style>
