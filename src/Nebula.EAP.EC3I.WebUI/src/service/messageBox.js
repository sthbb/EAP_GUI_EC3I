/**
 * Created by DingLiangLiang on 2020/4/9.
 */
'use strict';
import i18n from '../commn/i18n'
import el from 'element-ui'

export default {
    saveSuccess: () => el.Notification.success(i18n.t('a_save_success')),
    savefailed: () => el.Notification.error(i18n.t('a_save_failed')),
    execSuccess: () => el.Notification.success(i18n.t('a_exec_success')),
    execfailed: () => el.Notification.success(i18n.t('a_exec_failed')),
    not_find_data: () => el.Notification.warning(i18n.t('Not_Find_Data')),
    openSuccess: (msg) => el.Notification.success(msg),
    openFailed: (msg) => el.Notification.error(msg),
    openInfo: (msg) => el.Notification.info(msg),
    openWarning: (msg) => el.Notification.warning(msg),
    success: (msg) => el.Notification.success(msg),
    showMsg:(data)=>{if(data.data.isOk){el.Notification.success({message:data.data.message,position:"top-right"})}else {el.Notification.error({message:data.data.message,position:"top-right"})}}
}