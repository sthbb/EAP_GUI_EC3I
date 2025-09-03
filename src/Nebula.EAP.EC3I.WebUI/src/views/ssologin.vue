<template>
  <div class="bg"></div>
</template>

<script>
import jwtDecode from "jwt-decode"; // 导入 jwt-decode 库
import mockAdminToken from "@/utils/mockAdminToken.json";

export default {
  name: "ssologin",
  data() {
    return {
      lang: null,
      redirect: undefined,
    };
  },
  watch: {
    $route: {
      handler: function (route) {
        this.redirect = route.query && route.query.redirect;
      },
      immediate: true,
    },
  },
  mounted: function () {
    this.lang = this.$storage.lang.get();

    //本地测试使用
    // this.setTokenAndInfoAndRedirect(mockAdminToken);

    //线上环境使用
    this.handleLogin();
  },
  methods: {
    //处理登录事件
    async handleLogin() {
      //显示loading认证中
      const loading = this.$loading({
        lock: true,
        text: "Loading",
        spinner: "el-icon-loading",
        background: "rgba(0, 0, 0, 0.7)",
      });

      //获取登录的链接地址
      let loginUrl = null;
      try {
        //存储登录URL
        loginUrl = await this.getLoginUrl();
        this.$storage.openAuthLoginUrl.set(loginUrl);

        //存储门户首页URL
        let platformHomeUrl = loginUrl.split("#")[0] + "#/portal";
        this.$storage.platformHomeUrl.set(platformHomeUrl);
      } catch (ex) {
        console.log(ex);
        loading.close();
        return; //终止后续执行
      }

      //判断是否存在auth code若不存在,则直接跳转
      const code = this.$route.query.code;
      if (!code || code === "undefined") {
        //关闭loading
        loading.close();
        window.location.replace(loginUrl); //跳转并抵消后退
      }

      try {
        //获取的tokenAndInfo
        const tokenAndInfo = await this.getTokenAndInfo(code);
        //设置token和信息并跳转
        this.setTokenAndInfoAndRedirect(tokenAndInfo);
      } catch (ex) {
        console.log(ex);
      } finally {
        //关闭loading
        loading.close();
      }
    },

    ///获取登陆的地址
    async getLoginUrl() {
      //获取urlRes
      const urlRes = await this.$api.comm.getOpenAuthLoginUrl();
      console.log(urlRes, "获取的urlRes");
      if (!urlRes?.data) {
        throw new Error("未正确获取到登录地址");
      }
      const url = urlRes?.data;
      return url;
    },

    //获取token
    async getTokenAndInfo(code) {
      //tokenAndInfoRes
      const tokenAndInfoRes = await this.$api.comm.getTokenAndInfo(code);
      if (!tokenAndInfoRes?.data) {
        throw new Error("未获取到正确的token");
      }
      //tokenAndInfo
      const tokenAndInfo = tokenAndInfoRes?.data;
      return tokenAndInfo;
    },

    //设置token和信息并跳转
    setTokenAndInfoAndRedirect(res) {
      //存token
      const token = "Bearer " + res.token;
      //console.log("Get token:", token);
      this.$api.setToken(token);
      this.$storage.token.set(token);

      // 解码 JWT
      const decoded = jwtDecode(token);
      this.$set(res, "loginUser", {
        user_id: decoded["Id"],
        user_name:
          decoded["http://schemas.xmlsoap.org/ws/2005/05/identity/claims/name"],
        lang: decoded["Language"],
      });
      //存user
      this.$storage.user.set(res);

      //存router
      this.$router.refreshRouter(res.router);
      console.log("refresh Router:", res.router);

      //最后跳转
      this.$router.push({ path: this.redirect || "/" });
    },
  },
};
</script>

<style lang="scss"></style>
