/**
 * Created by DingLiangLiang on 2020/4/9.
 */
'use strict';
import i18n from "@/commn/i18n";

import XEUtils from 'xe-utils'
import VXEUtils from 'vxe-utils'
import VXETable from 'vxe-table'
import VXETablePluginExportXLSX from 'vxe-table-plugin-export-xlsx'
import VXETablePluginExportPDF from 'vxe-table-plugin-export-pdf'
import 'vxe-table/lib/index.css' //vxe-table
import '../../styles/vxe-table.scss' // cover some vxe-table styles
import './formatter'
import './renderer'
import './globalSettings'

export default {
    install: function (Vue) {
        Vue.use(VXEUtils, XEUtils)//VXETable依赖
 
        Vue.use(VXETable, {
            // 对组件内置的提示语进行国际化翻译
            i18n: (key, args) => i18n.t(key, args)
        })

        //vxe-table 默认支持导出 CSV、HTML、XML、TXT格式的文件，不支持 xlsx/pdf 文件
        VXETable.use(VXETablePluginExportXLSX)
        VXETable.use(VXETablePluginExportPDF)
    }
}