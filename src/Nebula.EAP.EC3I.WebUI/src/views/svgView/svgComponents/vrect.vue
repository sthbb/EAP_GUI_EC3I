<template>
  <svg>
    <rect
      :width="width"
      :height="height"
      :x="rectX"
      :y="rectY"
      stroke="#adea61"
      style="fill: black; stroke-width: 2"
    />
    <g>
      <circle :fill="topLeftColor" :cx="fromX" :cy="fromY" r="3" />
      <circle :fill="bottomRightColor" :cx="toX" :cy="toY" r="3" />
    </g>
  </svg>
</template>
<script>
export default {
  name: 'v-rect',
  props: {
    fromX: {
      type: Number,
      default: () => 0,
    },
    fromY: {
      type: Number,
      default: () => 0,
    },
    toX: {
      type: Number,
      default: () => 0,
    },
    toY: {
      type: Number,
      default: () => 0,
    },
    topLeftColor: {
      type: String,
      default: () => 'red',
    },
    bottomRightColor: {
      type: String,
      default: () => 'red',
    },
  },
  computed: {
    width() {
      return Math.abs(this.toX - this.fromX)
    },
    height() {
      return Math.abs(this.toY - this.fromY)
    },
    rectX() {
      return this.toX < this.fromX ? this.toX : this.fromX
    },
    rectY() {
      return this.toY < this.fromY ? this.toY : this.fromY
    },
  },
  data() {
    return {}
  },
  mounted() {
    this.draw()
  },
  methods: {
    draw() {},
  },
}
</script>
