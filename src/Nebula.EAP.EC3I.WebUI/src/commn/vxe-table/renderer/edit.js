import Vue from 'vue'
import ElementUI from '../../element'
import VXETable from 'vxe-table'
import iconPicker from '../../../component/iconPicker';//图标选择器
import i18n from '../../i18n'

Vue.use(iconPicker);
Vue.use(ElementUI);

/*******************自定义vx-table的渲染器***************************/

VXETable.renderer.add('icon', {
    // 激活模板
    renderEdit(h, renderOpts, {row, column}) {
        return [
            <icon-picker v-model={row[column.property]}/>
        ]
    },
    //显示模板
    renderCell(h, renderOpts, {row, column}) {
        return [
            <i class={row[column.property]}></i>
        ]
    }
})
VXETable.renderer.add('switch', {
    // 激活模板
    renderEdit(h, renderOpts, {row, column}) {
        //console.log(arguments)
        return [
            <el-switch v-model={row[column.property]}/>
        ]
    },
    //显示模板
    renderCell(h, renderOpts, {row, column}) {
        if (renderOpts.autoEdit) {
            return [
                <el-switch v-model={row[column.property]}/>
            ]
        } else return [
            <el-switch v-model={row[column.property]} disabled/>
        ]

    }
})

VXETable.renderer.add('action_edit', {
    // 激活模板
    renderEdit(h, renderOpts, {row, column, $table}) {
        console.log(arguments)
        let cancel = function () {
            $table.clearActived().then(() => $table.revertData(row));
        }
        return [<div>
            <vxe-button onClick={() => renderOpts.saveEvent(row)} size="mini" icon="fa fa-check" status="success">
            </vxe-button>
            <vxe-button onClick={cancel} icon="fa fa-remove" size="mini" status="danger">
            </vxe-button>
        </div>
        ]
    },
    //显示模板
    renderCell(h, renderOpts, {row, $table}) {
        let click = function () {
            $table.setActiveRow(row)
        };
        return [<div>
            <vxe-button type="text" onClick={click}  icon="fa fa-pencil"></vxe-button>
            <vxe-button type="text" status="danger" onClick={() => renderOpts.delEvent(row)}  icon="fa fa-trash"></vxe-button>
        </div>
        ]

    }
})

VXETable.renderer.add('action_edit_svrManagement', {
    // 激活模板
    renderEdit(h, renderOpts, {row, column, $table}) {
        console.log(arguments)
        let cancel = function () {
            $table.clearActived().then(() => $table.revertData(row));
        }
        return [<div>
            <vxe-button onClick={() => renderOpts.saveEvent(row)} size="mini" icon="fa fa-check" status="success">
            </vxe-button>
            <vxe-button onClick={() => renderOpts.cancelEvent(row)} size="mini" icon="fa fa-remove" status="danger">
            </vxe-button>
        </div>
        ]
    },
    //显示模板
    renderCell(h, renderOpts, {row, $table}) {
        let click = function () {
            $table.setActiveRow(row)
        };
        return [<div>
            <vxe-button type="text" onClick={click}  icon="fa fa-pencil"></vxe-button>
            <vxe-button type="text" status="danger" onClick={() => renderOpts.delEvent(row)}  icon="fa fa-trash"></vxe-button>
        </div>
        ]

    }
})

VXETable.renderer.add('action_edit_sfmList', {
    //显示模板
    renderCell(h, renderOpts, {row, $table}) {
        return [<div>
            <vxe-button type="text" status="danger" onClick={() => renderOpts.delEvent(row)}  icon="fa fa-trash"></vxe-button>
        </div>
        ]

    }
})

VXETable.renderer.add('job_action_edit', {
    // 激活模板
    renderEdit(h, renderOpts, {row, column, $table}) {
        //console.log(arguments)
        let cancel = function () {
            $table.clearActived().then(() => $table.revertData(row))
        }
        return [<div>
            <vxe-button type="text" onClick={() => renderOpts.saveEvent(row)} size="mini"  icon="fa fa-check" status="success">
            </vxe-button>
            <vxe-button type="text" onClick={cancel} icon="fa fa-remove" size="mini" status="danger">
            </vxe-button>
        </div>
        ]
    },
    //显示模板
    renderCell(h, renderOpts, {row, $table}) {
        let click = function () {
            $table.setActiveRow(row)
        }
        return [
            <div>
                <vxe-button type="text" status="primary" onClick={() => renderOpts.execEvent(row)}  icon="fa fa-play"></vxe-button>
                <vxe-button type="text" onClick={click}  icon="fa fa-pencil"></vxe-button>
                <vxe-button type="text" status="warning" onClick={() => renderOpts.stopEvent(row)}  icon="fa fa-pause"></vxe-button>
                <vxe-button type="text" status="success" onClick={() => renderOpts.recoverEvent(row)}  icon="fa fa-repeat"></vxe-button>
                <vxe-button type="text" status="danger" onClick={() => renderOpts.delEvent(row)}  icon="fa fa-trash"></vxe-button>
            </div>
        ]
    }
})

VXETable.renderer.add('trgtype', {
    // 激活模板
    renderEdit(h, renderOpts, {row, column}) {
        return [
            <div>
                <vxe-select v-model={row[column.property]} size="mini">
                    <vxe-option value='1' label="cron">cron</vxe-option>
                    <vxe-option value='0' label="simple">simple</vxe-option>
                </vxe-select>
            </div>
        ]
    },
    //显示模板
    renderCell(h, renderOpts, {row, column}) {
        return [
            <i class={row[column.property]}>{row[column.property] === 1 ? 'cron': 'simple'}</i>
        ]
    }
})

VXETable.renderer.add('inputtime', {
    // 激活模板
    renderEdit(h, renderOpts, {row, column}) {
        return [
            <vxe-input v-model={row[column.property]} placeholder="时间选择" type="datetime" transfer></vxe-input>
        ]
    },
    //显示模板
    renderCell(h, renderOpts, {row, column}) {
        return [
            <i class={row[column.property]}>{row[column.property]}</i>
        ]
    }
})
