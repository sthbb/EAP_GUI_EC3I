import { addClass } from './addClass' // 增加类的⽅法
export const foldMixins = {
  data() {
    return {
      foldStatus: false, // 搜索框是否折叠
      flag: false,
    }
  },
  mounted() {
    if (!this.flag) {
      addClass(this.$refs.ruleForm.$el, 'fold-meta')
      this.flag = true
    } // ⾸次只添加⼀次类名
    this.handleFold()
  },
  methods: {
    handleFold() {
      this.$refs.ruleForm.$el.style.overflow = 'hidden'
      if (this.foldStatus) {
        this.$refs.ruleForm.$el.style.height = 0 + 'px'
      } else {
        this.$refs.ruleForm.$el.style.height = 'auto'
      }
    },
  },
}
