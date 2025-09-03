<template>
  <div>
    <strip 
      class="strip-hist-item"
      v-for="(item,index) in stripmapdataList" :key="item.stripid"
      :interactive="interactive" 
      :ref="'strip_'+index"
      :id="'strip_'+index"
      :stripmapdata="item" 
      :ww="ww" 
      :hh="hh" 
      :gap="gap" 
      :isTrace="isTrace"
      :isShowLoacation="isShowLoacation"
      :isOffSetOne="isOffSetOne"
      :isShowStripDetail="isShowStripDetail"
      @HandleTraceAll="HandleTraceAll"
      @RightClick="RightClick" />
  </div>
</template>

<script>
import strip from './strip.vue';
import domtoimage from 'dom-to-image'
export default {
  name:'stripHist',
  components:{
    strip
  },
  props: {
        interactive: Boolean,
        ww: Number,                       //单元格宽度
        hh: Number,                       //单元格高度
        gap: Number,                      //单元格间隔
        isTrace:Boolean,                  //是否显示Die边框
        stripmapdataList: {               //基板数据集合
            type: Array,
            default: () => []
        },
        isShowLoacation: Boolean,         //显示坐标
        isOffSetOne: Boolean,             //是否从1开始
        isShowStripDetail:Boolean,        //是否显示基板详情
        minWidth: {                       //画板最小宽度
            type: Number,
            default: 1400,
        },
  },
  methods:{
    HandleTraceAll(data){
      //将自己和其他基板组件同样的位置也选择
      for(let i=0;i<this.stripmapdataList.length;i++){
        'strip_'+i !== data.curObj ? this.$refs['strip_'+i] && this.$refs['strip_'+i][0].ShowBin(data.loc) : '';
      }
    },
    RightClick(){
      //将自己和其他基板组件同样的位置也选择
      for(let i=0;i<this.stripmapdataList.length;i++)
      {
        this.$refs['strip_'+i] && this.$refs['strip_'+i][0].ConfigRestore();
      }
    },
    //打印svg
    printSvg()
    {
      //由于直接打印svg会变形，所以利用domtoimg将svg转换为图片再打印
      let node=this.$el;
      domtoimage.toPng(node,{
        width:node.scrollWidth,
        height:node.scrollHeight,
        cacheBust:true,
        bgcolor:'#fff',
        style:{
          margin:0,
          background:'#fff'
        }
      }).then((imgUrl)=>{
        var newWindow = window.open();
        let img=new Image();
        img.src=imgUrl;
        newWindow.document.body.appendChild(img);
        setTimeout(() => {
            newWindow.print();
        }, 1000);
      });
    }
  },
}
</script>
<style lang="scss" scoped>
.strip-hist-item{
  margin-bottom:10px;
  &:last-child{
    margin-bottom: 0;
  }
}
</style>
