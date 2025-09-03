<template>
  <v-rect
    v-bind="$attrs"
    v-on="$listeners"
    :config="{
      x: x + strokeWidth / 2,
      y: y + strokeWidth / 2,
      width: width - strokeWidth,
      height: height - strokeWidth,
      fill: fillColor
    }"
    :visibility="visible"
    :style="`stroke-width: ${strokeWidth};stroke: ${strokeColor};fill: ${fillColor};opacity: ${fillOpacity}`"
  />
</template>
<script>
export default {
  name: "Rectangle",
  props: {
    strokeColor: {
      type: String,
      default: () => "#ffffff",
    },
    strokeWidth: {
      type: Number,
      default: () => 0,
    },
    fillColor: {
      type: String,
      default: () => "#ffffff",
    },
    fillOpacity: {
      type: Number,
      default: () => 1,
    },
    width: {
      type: Number,
      default: () => 0,
    },
    height: {
      type: Number,
      default: () => 0,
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
