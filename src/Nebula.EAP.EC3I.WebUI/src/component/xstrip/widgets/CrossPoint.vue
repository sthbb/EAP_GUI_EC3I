<template>
  <g>
    <!--横线-->
    <line
      x1="0"
      :y1="y"
      :x2="width"
      :y2="y"
      :visibility="visible"
      :style="`stroke: blue; stroke-width: 2`"
    />
    <!--竖线-->
    <line
      :x1="x"
      y1="0"
      :x2="x"
      :y2="height"
      :visibility="visible"
      :style="`stroke: blue; stroke-width: 2`"
    />
  </g>
</template>
<script>

export default {
  name: "CrossPoint",
  props: {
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
