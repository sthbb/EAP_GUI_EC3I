<template>
  <vxe-select
    :value="prodType"
    :placeholder="placeholder"
    :clearable="clearable"
    :style="styleStr"
    @change="change"
    :disabled="disabled"
    :filterable="filterable"
    :transfer="transfer"
  >
    <vxe-option
      v-for="(item, index) in prodTypeList"
      :key="index"
      :value="item.value"
      :label="item.label"
    ></vxe-option>
  </vxe-select>
</template>

<script>
export default {
  model: {
    prop: "prodType",
    event: "change",
  },
  props: {
    placeholder: {
      type: String,
    },
    clearable: {
      type: Boolean,
      default: false,
    },
    styleStr: {
      type: String,
    },
    prodType: {
      type: String,
    },
    disabled: {
      type: Boolean,
      default: false,
    },
    filterable: {
      type: Boolean,
      default: false,
    },
    transfer: {
      type: Boolean,
      default: false,
    },
  },
  data() {
    return {
      prodTypeList: [],
    };
  },
  created() {
    this.initComboProdType();
  },
  methods: {
    //初始化产品型号/配方型号
    initComboProdType() {
      this.$api.eqpManagement.getProdTypeList().then((res) => {
        this.prodTypeList = res.data.map((item) => {
          return {
            id: item.ENUM_VAL,
            value: item.ENUM_VAL,
            label: item.ENUM_VAL,
          };
        });
      });
    },
    //改变事件
    change(event) {
      this.$emit("change", event.value);
    },
    //清空事件
    clear(event) {
      this.$emit("clear", event);
    },
  },
};
</script>
