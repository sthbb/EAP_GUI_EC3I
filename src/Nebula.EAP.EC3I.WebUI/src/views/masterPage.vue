<template>
  <div class="wrapper">
    <div class="header">
      <!-- 折叠按钮 -->
      <div class="collapse-btn" @click="collapseChage">
        <i class="el-icon-menu"></i>
      </div>
      <div class="logo"><img src="../assets/logo_white.png" /></div>
      <div class="des">
        {{ $t("master_title_ec3i") }}
      </div>
      <div class="header-right">
        <div class="header-right-con">
          <!-- BPM待办事项 -->
          <div class="btn-bpm-pedding" @click="bpmPedding">
            <el-tooltip
              effect="dark"
              :content="$t('mu_bpm_pedding')"
              placement="bottom"
            >
              <i class="el-icon-bell"></i>
            </el-tooltip>
          </div>
          <!-- 全屏显示 -->
          <div class="btn-fullscreen" @click="handleFullScreen">
            <el-tooltip
              effect="dark"
              :content="
                fullscreen
                  ? $t('master_exit_fullscreen')
                  : $t('master_fullscreen')
              "
              placement="bottom"
            >
              <i class="el-icon-rank"></i>
            </el-tooltip>
          </div>
          <!-- 退出系统 -->
          <div class="btn-logout" @click="logOut">
            <el-tooltip
              effect="dark"
              :content="$t('master_logout')"
              placement="bottom"
            >
              <i class="iconfont icon-log-out"></i>
            </el-tooltip>
          </div>
          <!-- 返回平台 -->
          <div class="btn-platform" @click="backToPlatform">
            <el-tooltip
              effect="dark"
              :content="$t('portal_index')"
              placement="bottom"
            >
              <i class="el-icon-house"></i>
            </el-tooltip>
          </div>
          <!-- 用户头像 -->
          <div class="user-avator">
            <!-- <img/>-->
            <i class="el-icon-user-solid" />
          </div>
          <!-- 用户名下拉菜单 -->
          <el-dropdown
            class="user-name"
            trigger="click"
            @command="handleCommand"
          >
            <span class="el-dropdown-link">
              {{ username }}
              <i class="el-icon-caret-bottom"></i>
            </span>
            <el-dropdown-menu slot="dropdown">
              <!--红光不需要用户管理-->
              <!--  <el-dropdown-item divided command="loginout">{{$t('master_userinfo')}}</el-dropdown-item>
                              <el-dropdown-item divided command="loginout">{{$t('master_changepwd')}}</el-dropdown-item>-->
              <!--      <el-dropdown-item divided command="download">{{$t('master_download')}}</el-dropdown-item>-->
              <el-dropdown-item divided command="loginout">{{
                $t("master_logout")
              }}</el-dropdown-item>
              <el-dropdown-item divided command="changepwd"
                >修改密码</el-dropdown-item
              >
              <el-dropdown-item divided command="cn">切换中文</el-dropdown-item>
              <el-dropdown-item divided command="en">English</el-dropdown-item>
              <el-dropdown-item divided command="ko">切换韩语</el-dropdown-item>
            </el-dropdown-menu>
          </el-dropdown>
        </div>
      </div>
    </div>
    <div class="sidebar">
      <!--左侧菜单 start    *********************************************************************-->
      <el-menu
        class="sidebar-el-menu"
        :collapse="collapse"
        background-color="#242f42"
        text-color="#bfcbd9"
        active-text-color="#20a0ff"
        unique-opened=""
        router=""
        :default-active="onRoutes"
      >
        <template v-for="menu in menus">
          <template v-if="menu.subs && menu.subs.length > 0">
            <el-submenu :index="menu.menu_id + ''" :key="menu.menu_id">
              <template slot="title">
                <i :class="menu.icon"></i>
                <span>{{ $t(menu.i18n_key) }}</span>
              </template>
              <template>
                <div v-for="subMenu in menu.subs" :key="subMenu.url">
                  <el-menu-item
                    :id="subMenu.url"
                    :index="subMenu.menu_id + ''"
                    :route="subMenu.url"
                  >
                    <i :class="subMenu.icon"></i>
                    <span>{{ $t(subMenu.i18n_key) }}</span>
                  </el-menu-item>
                </div>
              </template>
            </el-submenu>
          </template>
          <!--无二级菜单时-->
          <template v-else>
            <el-menu-item
              :id="menu.url"
              :index="menu.menu_id + ''"
              :route="menu.url"
              :key="menu.menu_id"
            >
              <i :class="menu.icon"></i>
              <span>{{ $t(menu.i18n_key) }}</span>
            </el-menu-item>
          </template>
        </template>
      </el-menu>
      <!--左侧菜单 end    *********************************************************************-->
    </div>
    <div class="content-box" :class="{ 'content-collapse': collapse }">
      <v-tags></v-tags>
      <!--内容 start    *********************************************************************-->
      <div class="content">
        <section class="app-main">
          <transition name="fade-transform" mode="out-in">
            <keep-alive>
              <router-view :key="key" @toPath="toPath" />
            </keep-alive>
          </transition>
        </section>
      </div>
      <!--内容 end    *********************************************************************-->
    </div>
    <vxe-modal
      ref="xModal"
      v-model="showEdit"
      :title="this.$t('tb_login_changepwd')"
      width="400"
      height="450"
      resize
      destroy-on-close
    >
      <template v-slot>
        <el-form
          ref="changePwd"
          :model="changePwd"
          :rules="changepwdRules"
          auto-complete="on"
          label-position="left"
        >
          <el-form-item prop="username">
            <span>{{ $t("frm_item_login_userid") }}</span>
            <el-input
              ref="username"
              v-model="username"
              name="username"
              type="text"
              tabindex="1"
              auto-complete="on"
              disabled
            />
          </el-form-item>
          <el-form-item prop="newpassword">
            <span>{{ $t("frm_item_login_newpwd") }}</span>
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
            <span>{{ $t("frm_item_login_newpwd_confirm") }}</span>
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
          <el-button
            type="primary"
            style="width: 100px; margin-left: 30px"
            @click="changepwdConfirm"
            >{{ $t("login_button_confirm") }}</el-button
          >
          <el-button
            type="info"
            style="width: 100px; margin-left: 80px"
            @click="changepwdCancle"
            >{{ $t("btn_cancel") }}</el-button
          >
        </el-form>
      </template>
    </vxe-modal>
  </div>
</template>

<script>
import axios from "axios";
import vTags from "../component/VTags";
//import local from '@/service/localData'

export default {
  name: "masterPage",
  components: {
    vTags,
  },
  data() {
    const validatePassword = (rule, value, callback) => {
      if (value.length < 1) {
        callback(new Error(this.$t("login_validate1")));
      } else {
        callback();
      }
    };
    return {
      /*  logo: require('../assets/logo.png'),*/
      collapse: false,
      fullscreen: false,
      showEdit: false,
      items: [],
      menus: [],
      changePwd: {
        newpassword: "",
        newpasswordconfirm: "",
      },
      changepwdRules: {
        newpassword: [
          { required: true, trigger: "blur", validator: validatePassword },
        ],
        newpasswordconfirm: [
          { required: true, trigger: "blur", validator: validatePassword },
        ],
      },
    };
  },
  computed: {
    username() {
      let res = this.$storage.user.get();
      if (!!res["loginUser"]) {
        return res["loginUser"]["user_name"] ?? "";
        // return username.lang === "EN" ?
        //     (username.user_name ? username.user_name : username.user_id) :
        //     (username.user_name_en ? username.user_name_en : username.user_id)
      } else return "anonymous";
    },

    key() {
      return this.$route.path;
    },
    onRoutes() {
      return this.$route.path.replace("/", "");
    },
  },
  methods: {
    handleCommand(command) {
      switch (command) {
        case "loginout":
          localStorage.removeItem("ms_username");
          this.$router.push("/login");
          break;
        case "en":
          this.$api.lang.setEn();
          break;
        case "cn":
          this.$api.lang.setCn();
          break;
        case "ko":
          this.$api.lang.setKo();
          break;
        case "changepwd":
          this.showEdit = true;
          break;
        default:
          break;
      }
    },
    // 侧边栏折叠
    collapseChage() {
      this.collapse = !this.collapse;
      this.$storage.master_page.collapse.set(this.collapse);
    },
    bpmPedding() {
      //跳转至待办事项
      this.$router.push("bpmTask").catch((err) => {
        if (err.name !== "NavigationDuplicated") {
          this.$router.replace("bpmTask");
        }
      });
    },
    backToPlatform() {
      const platformHomeUrl = this.$storage.platformHomeUrl.get() ?? "";
      if (!!platformHomeUrl) {
        window.location.replace(platformHomeUrl);
      } else {
        this.$show.openFailed(this.$t("to_portal_index_fail"));
      }
    },
    downLoad() {
      this.$XModal.confirm(this.$t("alert_txt_download_001")).then((type) => {
        //'确认下载手册'
        if (type === "confirm") {
          this.$api.systemManagement.downLoad().then((res) => {
            const blob = new Blob([res.data], {
              type: "application/octet-stream;chartset=gbk",
            });
            const a = document.createElement("a");
            const URL = window.URL || window.webkitURL;
            const herf = URL.createObjectURL(blob);
            a.href = herf;
            a.download = "EAP使用手册.pdf";
            document.body.appendChild(a);
            a.click();
            document.body.removeChild(a);
            window.URL.revokeObjectURL(herf);
          });
        }
      });
    },
    // 全屏事件
    handleFullScreen() {
      let element = document.documentElement;
      if (this.fullscreen) {
        if (document.exitFullscreen) {
          document.exitFullscreen();
        } else if (document.webkitCancelFullScreen) {
          document.webkitCancelFullScreen();
        } else if (document.mozCancelFullScreen) {
          document.mozCancelFullScreen();
        } else if (document.msExitFullscreen) {
          document.msExitFullscreen();
        }
      } else {
        if (element.requestFullscreen) {
          element.requestFullscreen();
        } else if (element.webkitRequestFullScreen) {
          element.webkitRequestFullScreen();
        } else if (element.mozRequestFullScreen) {
          element.mozRequestFullScreen();
        } else if (element.msRequestFullscreen) {
          // IE11
          element.msRequestFullscreen();
        }
      }
      this.fullscreen = !this.fullscreen;
    },
    logOut() {
      //清空sessionStorage
      this.$storage?.token?.del?.();
      this.$storage?.user?.del?.();

      //跳转至登录页
      this.$router.push("ssologin");
    },
    changepwdConfirm() {
      this.$refs.changePwd.validate((valid) => {
        if (valid) {
          if (this.changePwd.newpasswordconfirm != this.changePwd.newpassword) {
            this.$show.openFailed(this.$t("login_passwordchange_error"));
            return;
          }
          var data = {
            uid: this.username,
            pwd: this.changePwd.newpasswordconfirm,
          };
          this.$api.systemManagement
            .changepwd(data)
            .then((res) => {
              this.changePwd.newpassword = "";
              this.changePwd.newpasswordconfirm = "";
              this.$show.openSuccess(this.$t("login_passwordchange_success"));
            })
            .catch((e) => {
              this.changePwd.newpassword = "";
              this.changePwd.newpasswordconfirm = "";
              return false;
            });

          this.showEdit = false;
        } else {
          return false;
        }
      });
    },
    changepwdCancle() {
      this.changePwd.newpassword = "";
      this.changePwd.newpasswordconfirm = "";
      this.showEdit = false;
    },
    toPath(routePath, routeData) {
      this.$router.push({ path: routePath, query: routeData });
    },
  },
  mounted() {
    let user = this.$storage.user.get();
    if (user && user.menus) {
      this.menus = user.menus;
    }

    //如果可视区域小于1500自动收起菜单栏, 酌情开启
    if (document.body.clientWidth < 1500) {
      // this.collapseChage();
    }
    let coll = this.$storage.master_page.collapse.get();
    if (coll === "") {
      this.collapse = false;
      this.$storage.master_page.collapse.set(false);
    } else {
      this.collapse = coll;
    }
  },
};
</script>
<style lang="scss">
* {
  margin: 0;
  padding: 0;
  font-family: "Helvetica Neue", Helvetica, "PingFang SC", "Hiragino Sans GB",
    "Microsoft YaHei", "微软雅黑", Arial, sans-serif;
}

a {
  text-decoration: none;
}

.header {
  background-color: #242f42;
}

.collapse-btn:hover {
  background: #283446;
}

.app-main {
  height: 100%;
}

.content-box {
  position: absolute;
  left: 199px;
  right: 0;
  top: 70px;
  bottom: 0;
  padding-bottom: 30px;
  -webkit-transition: left 0.3s ease-in-out;
  transition: left 0.3s ease-in-out;
  background: #f0f0f0;
}

.content {
  width: auto;
  height: 100%;
  padding: 10px;
  // overflow-y: scroll;
  box-sizing: border-box;
}

.content-collapse {
  left: 65px;
}

.header {
  position: relative;
  box-sizing: border-box;
  width: 100%;
  height: 70px;
  font-size: 22px;
  color: #fff;
}

.collapse-btn {
  float: left;
  padding: 0 21px;
  cursor: pointer;
  line-height: 70px;
}

.header .logo {
  float: left;
  width: 70px;
  line-height: 70px;

  img {
    width: 50px;
    margin-top: 10px;
  }
}

.header .des {
  float: left;
  width: 370px;
  line-height: 70px;
  letter-spacing: 2px;
}

.header-right {
  float: right;
  padding-right: 10px;
}

.header-right-con {
  display: flex;
  height: 70px;
  align-items: center;
}

.user-name {
  margin-left: 10px;
}

.user-avator {
  margin-left: 20px;
}

.user-avator img {
  display: block;
  width: 40px;
  height: 40px;
  border-radius: 50%;
}

.el-dropdown-link {
  color: #fff;
  cursor: pointer;
}

.el-dropdown-menu__item {
  text-align: center;
}

.btn-bpm-pedding {
  margin: 0 15px;
  font-size: 20px;
  position: relative;
  width: 20px;
  height: 20px;
  line-height: 20px;
  text-align: center;
  border-radius: 15px;
  cursor: pointer;
}
.btn-fullscreen {
  transform: rotate(45deg);
  margin-right: 5px;
  font-size: 24px;
  position: relative;
  width: 25px;
  height: 25px;
  line-height: 25px;
  text-align: center;
  border-radius: 15px;
  cursor: pointer;
}
.btn-download {
  transform: rotate(45deg);
  margin-right: 10px;
  font-size: 24px;
  position: relative;
  width: 30px;
  height: 30px;
  line-height: 30px;
  text-align: center;
  border-radius: 15px;
  cursor: pointer;
}
.btn-logout {
  padding-left: 10px;
  margin-right: 5px;
  font-size: 24px;
  position: relative;
  width: 30px;
  height: 30px;
  line-height: 30px;
  text-align: center;
  border-radius: 15px;
  cursor: pointer;
}
.btn-platform {
  margin: 0 10px;
  font-size: 20px;
  position: relative;
  width: 20px;
  height: 20px;
  line-height: 20px;
  text-align: center;
  border-radius: 15px;
  cursor: pointer;
}
.sidebar {
  display: block;
  position: absolute;
  left: 0;
  top: 70px;
  bottom: 0;
  overflow-y: scroll;
}

.el-menu-item.is-active {
  color: #6cc1ff !important;
  background-color: #3a4b60 !important;
}

.sidebar::-webkit-scrollbar {
  width: 0;
}

.sidebar-el-menu:not(.el-menu--collapse) {
  width: 200px;
}

.sidebar > ul {
  height: 100%;
}

.el-menu-item [class^="fa"] {
  margin-right: 5px;
  width: 24px;
  text-align: center;
  font-size: 18px;
  vertical-align: middle;
}
</style>
