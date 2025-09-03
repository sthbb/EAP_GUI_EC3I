<template>
  <v-group>
    <!--十字线-->
    <!--中间的小方块-->
    <rectangle
      :width="rectWidth"
      :height="rectHeight"
      :x="x - rectWidth / 2"
      :y="y - rectHeight / 2"
      :fillColor="rectColor"
      :fillOpacity="rectOpacity"
      :strokeWidth="rectStrokeWidth"
      :strokeColor="rectStrokeColor"
      :visible="visible"
    />

    <!--横线-->
    <v-line
      :config="{
        stroke: '#ff0000',
        strokeWidth: 2,
        points: [0, y, width, y],
      }"
    />
    <!--竖线-->
    <v-line
      :config="{
        stroke: '#ff0000',
        strokeWidth: 2,
        points: [x, 0, x, height],
      }"
    />
  </v-group>
</template>
<script>
import Rectangle from "./Rectangle";

export default {
  name: "CrossPoint",
  components: {
    rectangle: Rectangle,
  },
  props: {
    rectWidth: {
      type: Number,
      default: () => 0,
    },
    rectHeight: {
      type: Number,
      default: () => 0,
    },
    rectColor: {
      type: String,
      default: () => "#ffffff",
    },
    rectOpacity: {
      type: Number,
      default: () => 1,
    },
    rectStrokeWidth: {
      type: Number,
      default: () => 0,
    },
    rectStrokeColor: {
      type: String,
      default: () => "#ffffff",
    },

    width: {
      type: Number,
      default: () => 0,
    },
    height: {
      type: Number,
      default: () => 0,
    },
    strokeWidth: {
      type: Number,
      default: () => 0,
    },
    strokeColor: {
      type: String,
      default: () => "#ffffff",
    },

    x: {
      type: Number,
      default: () => 0,
    },
    y: {
      type: Number,
      default: () => 0,
    },
    visible: {
      type: String,
      default: () => "visible", //visible|hidden
    },
  },
};
</script>
