<template>
    <div id="app">
        <router-view/>
    </div>
</template>

<script>

    import * as PIXI from 'pixi.js'
    export default {
        name: 'App',
        methods: {
            test() {
                this.$msg.sendApiError('123456')
            }
        },
        mounted() {
            this.$msg.listenApiError(function (t, e) {
            })
            let type = "canvas";
            if (!PIXI.utils.isWebGLSupported()) {
                type = "canvas"
            }

            PIXI.utils.sayHello(type)

        }
    }
</script>
<style>

</style>
