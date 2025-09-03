<template>
  <div class="bg">
    <table class="login" border="0" cellspacing="0" cellpadding="0">
      <tr>
        <td rowspan="2">&nbsp;</td>
        <td class="logo">
          <img src="../assets/logo.png">
        </td>
      </tr>
      <tr>
        <td class="login-form">
          <el-form ref="loginForm" :model="loginForm" :rules="loginRules" auto-complete="on" label-position="left">
            <h3 class="title"> {{ this.$t('login_title_ec3i') }}</h3>
            <el-form-item prop="username">
              <span class="svg-container"><span class="iconfont icon-user"></span></span>
              <el-input
                  ref="username"
                  v-model="loginForm.username"
                  :placeholder="this.$t('login_userId')"
                  name="username"
                  type="text"
                  tabindex="1"
                  auto-complete="on"
              />
            </el-form-item>

            <el-form-item prop="password">
              <span class="svg-container"><span class="iconfont icon-password"></span></span>
              <el-input
                  :key="passwordType"
                  ref="password"
                  v-model="loginForm.password"
                  :type="passwordType"
                  :placeholder="this.$t('login_password')"
                  name="password"
                  tabindex="2"
                  auto-complete="on"
                  @keyup.enter.native="handleLogin"
              />
              <span class="show-pwd" @click="showPwd"><span class="iconfont"
                                                            :class="[passwordType === 'password'  ? 'icon-password-not-view' : 'icon-password-visible']"></span></span>
            </el-form-item>
            <el-form-item prop="lang">
              <span class="svg-container"><span class="iconfont icon-language"></span></span>
              <el-select v-model="lang" :placeholder="this.$t('login_language')" @change="changeLang">
                <el-option label="中文" :value="this.$api.lang.zh_CN"></el-option>
                <el-option label="English" :value="this.$api.lang.en_US"></el-option>
                <el-option label="韩语" :value="this.$api.lang.ko"></el-option>
              </el-select>
            </el-form-item>

            <el-button :loading="loading" type="primary" style="width:100%;margin-bottom:30px;"
                       @click.native.prevent="handleLogin">{{ this.$t('login_button') }}
            </el-button>
          </el-form>
        </td>
      </tr>
    </table>
    <vxe-modal ref="xModal" v-model="showEdit" :title="this.$t('tb_login_changepwd')" width="400" height="450" resize
               destroy-on-close>
      <template v-slot>
        <el-form ref="changePwd" :model="changePwd" :rules="changepwdRules" auto-complete="on" label-position="left">
          <el-form-item prop="username">
            <span>用户名</span>
            <el-input
                ref="username"
                v-model="loginForm.username"
                name="username"
                type="text"
                tabindex="1"
                auto-complete="on"
                disabled
            />
          </el-form-item>
          <el-form-item prop="newpassword">
            <span>新密码</span>
            <el-input
                ref="username"
                v-model="changePwd.newpassword"
                name="username"
                tabindex="1"
                auto-complete="on"
                key="password"
                type="password"
            />
          </el-form-item>
          <el-form-item prop="newpasswordconfirm">
            <span>确认新密码</span>
            <el-input
                ref="username"
                v-model="changePwd.newpasswordconfirm"
                name="username"
                tabindex="1"
                auto-complete="on"
                key="password"
                type="password"
            />
          </el-form-item>
          <el-button type="primary" style="width:100px;margin-left:30px;" @click="changepwdConfirm">{{$t('login_button_confirm')}}</el-button>
          <el-button type="info" style="width:100px;margin-left:80px;" @click="changepwdCancle">{{$t('btn_cancel')}}</el-button>
        </el-form>
      </template>
    </vxe-modal>
  </div>
</template>

<script>

export default {
  name: 'Login',
  data() {
    const validateUsername = (rule, value, callback) => {
      callback()
    }
    const validatePassword = (rule, value, callback) => {
      if (value.length < 1) {
        callback(new Error(this.$t('login_validate1')))
      } else {
        callback()
      }
    }
    return {
      lang: null,
      showEdit: false,
      loginForm: {
        username: 'admin',
        password: '1',
      },
      changePwd: {
        newpassword: '',
        newpasswordconfirm: '',
      },
      loginRules: {
        username: [{required: true, trigger: 'blur', validator: validateUsername}],
        password: [{required: true, trigger: 'blur', validator: validatePassword}],
      },
      changepwdRules: {
        newpassword: [{required: true, trigger: 'blur', validator: validatePassword}],
        newpasswordconfirm: [{required: true, trigger: 'blur', validator: validatePassword}]
      },
      loading: false,
      passwordType: 'password',
      redirect: undefined
    }
  },
  watch: {
    $route: {
      handler: function (route) {
        this.redirect = route.query && route.query.redirect
      },
      immediate: true
    }
  },
  mounted: function () {
    console.log("mounted login");
    this.lang = this.$storage.lang.get();
  },
  methods: {
    changeLang() {
      this.$api.lang.setLanguage(this.lang)
      this.$storage.lang.set(this.lang);
    },
    showPwd() {
      if (this.passwordType === 'password') {
        this.passwordType = ''
      } else {
        this.passwordType = 'password'
      }
      this.$nextTick(() => {
        this.$refs.password.focus()
      })
    },
    handleLogin() {
      this.$refs.loginForm.validate(valid => {
        if (valid) {
          this.loading = true

          this.$api.comm.login(this.loginForm.username, this.loginForm.password).then(result => {
            let res = result.data;
            console.log("res:", res);
            let token = "Bearer " + res.token;
            //console.log("Get token:",token);
            this.$api.setToken(token);
            this.$storage.token.set(token);
            //console.log("Set token:",this.$storage.token.get());
            this.$storage.user.set(res);
            //console.log( "Set User:",this.$storage.user.get());
            this.$router.refreshRouter(res.router)
            //console.log( "refresh Router:",res.router);
            //初始密码，强制改密码
            if (this.loginForm.password == '123456') {
              this.showEdit = true
            } else {
              this.$router.push({path: this.redirect || '/'})
            }
            //console.log( " Router redirect:",this.redirect || '/');
            this.loading = false
          })
              .catch((e) => {
                this.loading = false;
              })
        } else {
          console.log('error submit!!')
          return false
        }
      })
    },
    changepwdConfirm() {
      this.$refs.changePwd.validate(valid => {
        if (valid) {
          if (this.changePwd.newpasswordconfirm != this.changePwd.newpassword) {
            this.$show.openFailed(this.$t('login_passwordchange_error'))
            return;
          }
          var data = {
            uid: this.loginForm.username,
            pwd: this.changePwd.newpasswordconfirm
          }
          this.$api.systemManagement.changepwd(data)
              .then(res => {
                this.changePwd.newpassword = ''
                this.changePwd.newpasswordconfirm = ''
                this.$show.openSuccess(this.$t('login_passwordchange_success'))
                this.$router.push({path: this.redirect || '/'})
              })
              .catch((e) => {
                console.log('error submit!!')
                this.changePwd.newpassword = ''
                this.changePwd.newpasswordconfirm = ''
                return false
              });

          this.showEdit = false;
        } else {
          console.log('error submit!!')
          return false
        }
      })
    },
    changepwdCancle() {
      this.changePwd.newpassword = ''
      this.changePwd.newpasswordconfirm = ''
      this.showEdit = false
    },
  }
}
</script>

<style lang="scss">
$cursor: #0d0d0d;
$bg: #2d3a4b;
$dark_gray: #889aa4;
$light_gray: #1e1f18;
$bg_color: rgba(71, 71, 71, 0.5);
$login_form_bg_color: rgba(255, 255, 255, 0.9);

@supports (-webkit-mask: none) and (not (cater-color: $cursor)) {
  .login-form .el-input input {
    color: $cursor;
  }
}

.login {
  position: relative;
  width: 75vw;
  height: 80vh;
  max-width: 100%;
  margin: 10vh auto;
  overflow: hidden;
  background: url(../assets/login_images/bg_03.jpg) no-repeat top left;
  background-size: cover;


  .title {
    font-size: 30px;
    color: $light_gray;
    text-align: center;
    font-weight: bold;
    margin-top: 10px;
    margin-bottom: 80px;
  }

  .logo {
    width: 530px;
    background-color: $login_form_bg_color;
    padding: 10px 1vw;
    vertical-align: top;
    text-align: right;
    height: 70px;

    img {
      height: 70px;
    }

  }

  .login-form {
    width: 530px;
    background-color: $login_form_bg_color;
    padding: 0 5vw;
    vertical-align: top;
    text-align: center;
  }

}

.login-form {
  .svg-container {
    padding: 6px 5px 6px 15px;
    color: $dark_gray;
    vertical-align: middle;
    width: 30px;
    display: inline-block;
  }


  .show-pwd {
    position: absolute;
    right: 10px;
    top: 7px;
    font-size: 16px;
    color: $dark_gray;
    cursor: pointer;
    user-select: none;
  }

  .el-select {
    display: inline-block;
    height: 47px;
    width: 80%;

    .el-input {
      width: 100%;
    }
  }


  .el-input {
    display: inline-block;
    height: 47px;
    width: 85%;

    input {
      background: transparent;
      border: 0px;
      -webkit-appearance: none;
      border-radius: 0px;
      padding: 12px 5px 12px 15px;
      color: $light_gray;
      height: 47px;
      caret-color: $cursor;

      &:-webkit-autofill {
        //box-shadow: 0 0 0px 1000px $bg inset !important;
        //-webkit-text-fill-color: $cursor !important;
        -webkit-transition-delay: 99999s;
        -webkit-transition: color 99999s ease-out, background-color 99999s ease-out;
      }
    }
  }

  .el-form-item {
    border: 1px solid rgba(255, 255, 255, 0.1);
    background: rgba(0, 0, 0, 0.1);
    border-radius: 5px;
    color: #454545;
  }
}

.bg {
  position: fixed;
  overflow: hidden;
  width: 100%;
  height: 100%;
  top: 0;
  left: 0;
  margin: 0;
  padding: 0;
  z-index: 0;

  &:before {
    content: '';
    position: absolute;
    width: 100%;
    height: 100%;
    top: 0;
    left: 0;
    margin: 0;
    padding: 0;
    z-index: -2;
    filter: blur(2px);
    background: url(../assets/login_images/bg_03.jpg) no-repeat top left;
    background-size: cover;
    animation: imageAnimation 36s linear infinite 0s;
  }

  &:after {
    content: '';
    position: absolute;
    width: 100%;
    height: 100%;
    top: 0;
    left: 0;
    margin: 0;
    padding: 0;
    z-index: -1;
    background-color: $bg_color;
  }

  @keyframes imageAnimation {
    0% {
      opacity: 0;
      animation-timing-function: ease-in;
    }
    5% {
      opacity: 1;
      animation-timing-function: ease-out;
    }
    8% {
      opacity: 1;
      transform: scale(1.05);
    }
    17% {
      opacity: 1;
      transform: scale(1.1);
    }

    100% {
      opacity: 0;
      transform: scale(1.1)
    }
  }
}


</style>
