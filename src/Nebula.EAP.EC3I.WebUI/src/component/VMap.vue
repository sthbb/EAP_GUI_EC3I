<template>
  <div @click="pop"></div>
</template>

<script>
import * as pixi from "pixi.js";

export default {
  name: "VMap",
  data() {
    return {
      app: null,
      colors: ["75F4F4", "90E0F3", "B8B3E9", "D999B9"]
    };
  },
  mounted() {
    this.app = new pixi.Application({
      transparent: true,
      antialias: true
    });
    this.$el.appendChild(this.app.view);
    this.app.renderer.view.style.display = "block";
    this.app.renderer.autoResize = true;
    this.app.renderer.resize(window.innerWidth, window.innerHeight);
  },
  methods: {
    pop(event) {
      let mouse_x = event.x,
          mouse_y = event.y;

      /* for (let i = 0; i < 50; i++) {
         let particle = new pixi.Graphics();
         let rand = anime.random(1, this.colors.length);
         particle.beginFill("0xff00ff");
         particle.drawCircle(0, 0, 4);
         particle.endFill();
         particle.x = mouse_x;
         particle.y = mouse_y;
         this.app.stage.addChild(particle);
       }*/

    }
  }
};
</script>

<style scoped>

</style>