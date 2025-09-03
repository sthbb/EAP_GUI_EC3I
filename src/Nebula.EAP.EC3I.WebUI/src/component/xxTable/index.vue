<template>
  <vxe-table
        border
        keep-source
        align="center"
        ref="xTable"
        :height="tableHeight"
        :edit-rules="validRules"
        :edit-config="{
          trigger: 'manual',
          mode: 'row',
          showStatus: true,
          autoClear: false,
        }"
        :import-config="{
          remote: true,
          importMethod: this.importEvent,
          types: ['xls', 'xlsx', 'txt'],
          modes: ['insert'],
        }"
        :data="tableData"
      >
      <slot></slot>
  </vxe-table>
</template>

<script>
export default {
    props:{

    }
}
</script>

<style>

</style>