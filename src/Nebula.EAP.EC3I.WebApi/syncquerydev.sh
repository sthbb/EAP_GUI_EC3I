#!/bin/bash 
set -xe

#同步WEBQuery的链接地址
SYNC_DATA_URL=http://192.168.1.163:5001/api/Common/SyncWebQuery

#高亮打印
function LIGHT_PRINT { 
 echo -e "\033[32m ${1} \033[0m"
}

#同步WEBQuery
curl $SYNC_DATA_URL


#WEBQuery已经同步完毕
LIGHT_PRINT "WEBQuery已经同步完毕"

exit 0