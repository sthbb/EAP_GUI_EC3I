<template>
    <div class="my-filter-content">
        <div class="my-fc-search">
            <vxe-input type="text" v-model="option.data" placeholder="支持回车筛选" @keyup="keyupEvent" @input="changeOptionEvent"></vxe-input>
        </div>
        <div class="my-fc-footer">
            <vxe-button status="primary" @click="confirmFilterEvent">{{$t('f_ok')}}</vxe-button>
            <vxe-button @click="resetFilterEvent">{{$t('f_rest')}}</vxe-button>
        </div>
    </div>
</template>

<script>
    export default {
        name: 'FilterInput',
        props: {
            params: Object
        },
        data() {
            return {
                column: null,
                option: null
            }
        },
        watch: {
            params() {
                this.load()
            }
        },
        created() {
            this.load()
        },
        methods: {
            load() {
                // filters 可以配置多个，实际只用一个就可以满足需求了
                const {column} = this.params
                const option = column.filters[0]
                this.column = column
                this.option = option
            },
            changeOptionEvent() {
                const {params, option} = this
                const {$panel} = params
                const checked = !!option.data
                $panel.changeOption(null, checked, option)
            },
            keyupEvent({$event}) {
                const {params} = this
                const {$panel} = params
                if ($event.keyCode === 13) {
                    $panel.confirmFilter()
                }
            },
            confirmFilterEvent() {
                const {params} = this
                const {$panel} = params
                $panel.confirmFilter()
            },
            resetFilterEvent() {
                const {$panel} = this.params
                $panel.resetFilter()
            }
        }
    }
</script>

<style scoped lang="scss">
    .my-filter-content {
        padding: 10px;

        .my-fc-search {
            position: relative;
            padding: 5px 0;
        }

        .my-fc-footer {
            text-align: center;
            padding-top: 10px;
        }
    }
</style>
