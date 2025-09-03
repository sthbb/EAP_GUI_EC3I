<template>
  <g>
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
    <line
      x1="0"
      :y1="y"
      :x2="width"
      :y2="y"
      :visibility="visible"
      :style="`stroke: ${strokeColor}; stroke-width: ${strokeWidth}`"
    />
    <!--竖线-->
    <line
      :x1="x"
      y1="0"
      :x2="x"
      :y2="height"
      :visibility="visible"
      :style="`stroke: ${strokeColor}; stroke-width: ${strokeWidth}`"
    />
  </g>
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
