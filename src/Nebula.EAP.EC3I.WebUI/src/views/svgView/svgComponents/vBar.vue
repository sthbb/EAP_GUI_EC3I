<template>
  <div>
    <el-form :inline="true">
      <el-form-item label="宽度">
        <el-input-number
          v-model="innerWidth"
          :min="1"
          :step="1"
          @change="(val) => $emit('update:width', parseInt(val))"
          placeholder="宽度"
        >
        </el-input-number>
      </el-form-item>
      <el-form-item label="高度">
        <el-input-number
          v-model="innerHeight"
          :min="1"
          :step="1"
          @change="(val) => $emit('update:height', parseInt(val))"
          placeholder="高度"
        >
        </el-input-number>
      </el-form-item>
      <el-form-item label="缩放">
        <el-input-number
          v-model="innerZoom"
          :min="1"
          :step="1"
          @change="(val) => $emit('update:zoom', parseInt(val))"
        >
        </el-input-number>
      </el-form-item>
      <el-form-item
        ><el-button @click="orgShow">ORG</el-button></el-form-item
      >
      <el-form-item
        ><el-button @click="goldenOff">Golden off</el-button></el-form-item
      >
      <el-form-item
        ><el-button @click="targetOff">Target off</el-button></el-form-item
      >
      <el-form-item
        ><el-button @click="changeLine">Wire</el-button></el-form-item
      >
      <el-form-item
        ><el-button @click="changeBasilar">基板</el-button></el-form-item
      >
      <el-form-item
        ><el-button @click="changeRect">矩形</el-button></el-form-item
      ><el-form-item
        ><el-button @click="donwLoadPic">下载图片</el-button></el-form-item
      >
      <el-form-item
        ><el-button @click="handleUpJSON">上传JSON</el-button></el-form-item
      >
      <el-form-item
        ><el-button @click="handleDownJSON">下载JSON</el-button></el-form-item
      >
      <el-form-item
        ><el-button @click="handleClear">清空</el-button></el-form-item
      >
    </el-form>
  </div>
</template>
<script>
export default {
  name: 'v-basilar',
  props: {
    width: {
      type: Number,
    },
    height: {
      type: Number,
    },
    zoom: {
      type: Number,
    },
  },
  data() {
    return {
      innerWidth: this.width,
      innerHeight: this.height,
      innerZoom: this.zoom,
    }
  },
  watch: {
    width: {
      // eslint-disable-next-line no-unused-vars
      handler(newVal, oldVal) {
        if (newVal !== null && newVal !== undefined) {
          this.innerWidth = newVal
        }
      },
    },
    height: {
      // eslint-disable-next-line no-unused-vars
      handler(newVal, oldVal) {
        if (newVal !== null && newVal !== undefined) {
          this.innerHeight = newVal
        }
      },
    },
    zoom: {
      // eslint-disable-next-line no-unused-vars
      handler(newVal, oldVal) {
        if (newVal !== null && newVal !== undefined) {
          this.innerZoom = newVal
        }
      },
    },
  },
  mounted() {},
  methods: {
    changeLine() {
      this.$emit('changeLine')
    },
    changeBasilar() {
      this.$emit('changeBasilar')
    },
    changeRect() {
      this.$emit('changeRect')
    },
    donwLoadPic() {
      this.$emit('donwLoadPic')
    },
    handleUpJSON() {
      this.$emit('handleUpJSON')
    },
    handleDownJSON() {
      this.$emit('handleDownJSON')
    },
    handleClear() {
      this.$emit('handleClear')
    },
    targetOff() {
      this.$emit('targetOff')
    },
    orgShow() {
      this.$emit('orgShow')
    },
    goldenOff() {
      this.$emit('goldenOff')
    },
  },
}
</script>
