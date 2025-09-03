/**
 * 将基本服务注册为扩展方法
 */

'use strict';

import localData from './localData'
import api from './api'
import ept from './ept'
import msgHub from './msgHub'
import show from './messageBox'
import fileSaver from './fileSaver'
import x2js from 'x2js'
import echarts from "echarts/lib/echarts"
import mathUtils from "./mathUtils"
import recipeStrUtils from "./recipeStrUtils"
import binListUtils from "./binListUtils"

export default {
    install: function (Vue) {

        Vue.prototype.$api = api;
        Vue.prototype.$ept = ept;
        Vue.prototype.$msg = msgHub;
        Vue.prototype.$storage = localData;
        Vue.prototype.$show = show;
        Vue.prototype.$fileSaver = fileSaver;
        Vue.prototype.$echarts = echarts
        Vue.prototype.$x2js = new x2js({attributePrefix : "$", selfClosingElements: false});
        Vue.prototype.$mathUtils = mathUtils;
        Vue.prototype.$recipeStrUtils = recipeStrUtils;
        Vue.prototype.$binListUtils = binListUtils;
        Vue.prototype.$flexColumnWidth = function(str) {
            let flexWidth = 0
            for (const char of str) {
                if ((char >= 'A' && char <= 'Z') || (char >= 'a' && char <= 'z')) {
                    // 如果是英文字符，为字符分配8个单位宽度
                    flexWidth += 10
                } else if (char >= '\u4e00' && char <= '\u9fa5') {
                    // 如果是中文字符，为字符分配20个单位宽度
                    flexWidth += 20
                } else {
                    // 其他种类字符，为字符分配5个单位宽度
                    flexWidth += 5
                }
            }
            if (flexWidth < 50) {
                // 设置最小宽度
                flexWidth = 200
            }
            if (flexWidth > 250) {
                // 设置最大宽度
                flexWidth = 250
            }
            return flexWidth + 'px'
        }
        Vue.prototype.$deepCopy = function(source){
            const deepClone = (obj) => {
                let objClone = Array.isArray(obj)?[]:{};
                if(obj && typeof obj==="object"){
                  for(let key in obj){
                      if(obj.hasOwnProperty(key)){
                          //判断ojb子元素是否为对象，如果是，递归复制
                          if(obj[key]&&typeof obj[key] ==="object"){
                              objClone[key] = deepClone(obj[key]);
                          }else{
                              //如果不是，简单复制
                              objClone[key] = obj[key];
                          }
                      }
                  }
                }
                return objClone;
            }
            return deepClone(source)
        } 
    }
}


