<template>
    <div class="dashboard-container">
        <div class="dashboard-text">name: {{ this.$route.meta.title }}</div>
        <div class="block">
            <span class="demonstration">默认</span>
            <el-date-picker
                    v-model="value1"
                    type="date"
                    :placeholder="$t('tg_choose_date')">
            </el-date-picker>
        </div>
        <el-row>
            <el-button @click="toZhCN()">中文</el-button>
            <el-button @click="toEn()">英文</el-button>
            {{ this.$t('c.login.title') }}
            {{home}}--->{{$t('el.datepicker.now')}}--->{{$t('c.home')}}

        </el-row>
    </div>
</template>

<script>
    export default {
        data() {
            return {
                value1: null,
                home: ''
            }
        },
        name: 'Test3',
        computed: {},
        methods: {
            toZhCN() {
                this.$i18n.locale = 'zh_CN'
                this.home = this.$i18n.t('el.datepicker.today')
                console.log(this.$i18n.messages.zh_CN);
            },
            toEn() {
                this.$i18n.locale = 'en_US'
                this.home = this.$i18n.t('el.datepicker.today')
            }
        }
    }
</script>

<style lang="scss" scoped>
    .dashboard {
        &-container {
            margin: 30px;
        }

        &-text {
            font-size: 30px;
            line-height: 46px;
        }
    }
</style>
