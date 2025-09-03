import Vue from 'vue'
import VXETable from 'vxe-table'
import XEUtils from 'xe-utils'

import FilterInput from './components/FilterInput.vue'

Vue.component(FilterInput.name, FilterInput)

// 创建一个简单的输入框筛选
VXETable.renderer.add('f_input', {
    // 不显示底部按钮，使用自定义的按钮
    isFooter: false,
    // 筛选模板
    renderFilter(h, renderOpts, params) {
        return [
            <filter-input params={params}></filter-input>
        ]
    },
    // 筛选方法
    filterMethod({option, row, column}) {
        const {data} = option
        const cellValue = XEUtils.get(row, column.property)
        return XEUtils.toString(cellValue).indexOf(data) > -1
    }
})

