declare @numRows int

select @numRows = count(*)
from Information_SCHEMA.columns
where ( Table_name='Clerk' and column_name='DateLastUpdated' )
  
-- print @numRows  

if (@numRows = 0)
begin
  
	alter table Clerk add
		[DateLastUpdated] [datetime] NULL

		exec('
update Clerk set DateLastUpdated = ''2015-01-07T13:47:55'' where Id=3137
update Clerk set DateLastUpdated = ''2015-01-07T13:58:27'' where Id=3137
update Clerk set DateLastUpdated = ''2015-01-07T13:58:42'' where Id=3165
update Clerk set DateLastUpdated = ''2015-01-07T13:59:03'' where Id=3046
update Clerk set DateLastUpdated = ''2015-01-07T13:59:25'' where Id=3058
update Clerk set DateLastUpdated = ''2015-01-07T13:59:30'' where Id=3058
update Clerk set DateLastUpdated = ''2015-01-07T13:59:37'' where Id=3058
update Clerk set DateLastUpdated = ''2015-01-07T13:59:39'' where Id=3058
update Clerk set DateLastUpdated = ''2015-01-07T14:00:10'' where Id=3007
update Clerk set DateLastUpdated = ''2015-01-07T14:01:08'' where Id=3043
update Clerk set DateLastUpdated = ''2015-01-07T14:02:01'' where Id=3126
update Clerk set DateLastUpdated = ''2015-01-07T14:03:43'' where Id=3126
update Clerk set DateLastUpdated = ''2015-01-07T14:04:15'' where Id=3094
update Clerk set DateLastUpdated = ''2015-01-07T14:04:55'' where Id=3095
update Clerk set DateLastUpdated = ''2015-01-08T09:36:10'' where Id=3137
update Clerk set DateLastUpdated = ''2015-01-08T11:12:36'' where Id=3137
update Clerk set DateLastUpdated = ''2015-01-08T15:09:51'' where Id=3004
update Clerk set DateLastUpdated = ''2015-01-08T15:12:15'' where Id=3003
update Clerk set DateLastUpdated = ''2015-01-08T15:12:45'' where Id=3044
update Clerk set DateLastUpdated = ''2015-01-08T15:13:33'' where Id=3052
update Clerk set DateLastUpdated = ''2015-01-08T15:13:39'' where Id=3052
update Clerk set DateLastUpdated = ''2015-01-08T15:14:08'' where Id=3073
update Clerk set DateLastUpdated = ''2015-01-08T15:14:40'' where Id=3074
update Clerk set DateLastUpdated = ''2015-01-08T15:15:10'' where Id=3079
update Clerk set DateLastUpdated = ''2015-01-08T15:15:41'' where Id=3092
update Clerk set DateLastUpdated = ''2015-01-08T15:16:32'' where Id=3125
update Clerk set DateLastUpdated = ''2015-01-08T15:17:13'' where Id=3126
update Clerk set DateLastUpdated = ''2015-01-08T15:17:22'' where Id=3126
update Clerk set DateLastUpdated = ''2015-01-08T15:17:44'' where Id=3128
update Clerk set DateLastUpdated = ''2015-01-08T15:18:12'' where Id=3127
update Clerk set DateLastUpdated = ''2015-01-08T15:18:48'' where Id=3130
update Clerk set DateLastUpdated = ''2015-01-08T15:19:03'' where Id=3129
update Clerk set DateLastUpdated = ''2015-01-08T15:19:35'' where Id=3134
update Clerk set DateLastUpdated = ''2015-01-08T15:19:57'' where Id=3135
update Clerk set DateLastUpdated = ''2015-01-08T15:20:44'' where Id=3136
update Clerk set DateLastUpdated = ''2015-01-08T15:21:18'' where Id=3137
update Clerk set DateLastUpdated = ''2015-01-08T15:21:24'' where Id=3137
update Clerk set DateLastUpdated = ''2015-01-08T15:21:52'' where Id=3140
update Clerk set DateLastUpdated = ''2015-01-08T15:22:16'' where Id=3142
update Clerk set DateLastUpdated = ''2015-01-08T15:22:46'' where Id=3145
update Clerk set DateLastUpdated = ''2015-01-08T15:23:07'' where Id=3146
update Clerk set DateLastUpdated = ''2015-01-08T15:23:26'' where Id=3147
update Clerk set DateLastUpdated = ''2015-01-08T15:23:53'' where Id=3148
update Clerk set DateLastUpdated = ''2015-01-08T15:24:13'' where Id=3149
update Clerk set DateLastUpdated = ''2015-01-08T15:24:36'' where Id=3152
update Clerk set DateLastUpdated = ''2015-01-08T15:24:52'' where Id=3151
update Clerk set DateLastUpdated = ''2015-01-08T15:25:07'' where Id=3157
update Clerk set DateLastUpdated = ''2015-01-08T15:25:44'' where Id=3158
update Clerk set DateLastUpdated = ''2015-01-08T15:39:23'' where Id=3159
update Clerk set DateLastUpdated = ''2015-01-08T15:39:50'' where Id=3160
update Clerk set DateLastUpdated = ''2015-01-08T15:40:45'' where Id=3162
update Clerk set DateLastUpdated = ''2015-01-08T15:42:34'' where Id=3163
update Clerk set DateLastUpdated = ''2015-01-08T15:42:56'' where Id=3164
update Clerk set DateLastUpdated = ''2015-01-08T15:58:35'' where Id=3165
update Clerk set DateLastUpdated = ''2015-01-08T16:04:39'' where Id=3168
update Clerk set DateLastUpdated = ''2015-01-08T16:04:57'' where Id=3167
update Clerk set DateLastUpdated = ''2015-01-08T16:05:16'' where Id=3170
update Clerk set DateLastUpdated = ''2015-01-08T16:06:47'' where Id=3172
update Clerk set DateLastUpdated = ''2015-01-08T16:07:20'' where Id=3171
update Clerk set DateLastUpdated = ''2015-01-08T16:07:32'' where Id=3171
update Clerk set DateLastUpdated = ''2015-01-08T16:07:51'' where Id=3173
update Clerk set DateLastUpdated = ''2015-01-08T16:08:16'' where Id=3174
update Clerk set DateLastUpdated = ''2015-01-08T16:08:27'' where Id=3174
update Clerk set DateLastUpdated = ''2015-01-08T16:09:29'' where Id=3175
update Clerk set DateLastUpdated = ''2015-01-08T16:10:14'' where Id=3177
update Clerk set DateLastUpdated = ''2015-01-08T16:10:36'' where Id=3006
update Clerk set DateLastUpdated = ''2015-01-08T16:11:09'' where Id=3008
update Clerk set DateLastUpdated = ''2015-01-08T16:11:28'' where Id=3008
update Clerk set DateLastUpdated = ''2015-01-08T16:12:01'' where Id=3010
update Clerk set DateLastUpdated = ''2015-01-08T16:12:19'' where Id=3012
update Clerk set DateLastUpdated = ''2015-01-08T16:13:13'' where Id=3013
update Clerk set DateLastUpdated = ''2015-01-08T16:13:41'' where Id=3014
update Clerk set DateLastUpdated = ''2015-01-08T16:14:31'' where Id=3022
update Clerk set DateLastUpdated = ''2015-01-08T16:14:55'' where Id=3023
update Clerk set DateLastUpdated = ''2015-01-08T16:15:06'' where Id=3024
update Clerk set DateLastUpdated = ''2015-01-08T16:15:40'' where Id=3025
update Clerk set DateLastUpdated = ''2015-01-08T16:15:59'' where Id=3026
update Clerk set DateLastUpdated = ''2015-01-08T16:16:05'' where Id=3026
update Clerk set DateLastUpdated = ''2015-01-08T16:16:22'' where Id=3027
update Clerk set DateLastUpdated = ''2015-01-08T16:16:49'' where Id=3028
update Clerk set DateLastUpdated = ''2015-01-08T16:17:05'' where Id=3029
update Clerk set DateLastUpdated = ''2015-01-08T16:17:24'' where Id=3029
update Clerk set DateLastUpdated = ''2015-01-08T16:17:43'' where Id=3030
update Clerk set DateLastUpdated = ''2015-01-08T16:18:09'' where Id=3031
update Clerk set DateLastUpdated = ''2015-01-08T16:18:21'' where Id=3032
update Clerk set DateLastUpdated = ''2015-01-08T16:18:36'' where Id=3036
update Clerk set DateLastUpdated = ''2015-01-08T16:18:52'' where Id=3035
update Clerk set DateLastUpdated = ''2015-01-08T16:19:04'' where Id=3035
update Clerk set DateLastUpdated = ''2015-01-08T16:19:51'' where Id=3038
update Clerk set DateLastUpdated = ''2015-01-08T16:20:26'' where Id=3039
update Clerk set DateLastUpdated = ''2015-01-08T16:20:47'' where Id=3040
update Clerk set DateLastUpdated = ''2015-01-08T16:21:06'' where Id=3042
update Clerk set DateLastUpdated = ''2015-01-08T16:21:23'' where Id=216216
update Clerk set DateLastUpdated = ''2015-01-08T16:21:53'' where Id=3045
update Clerk set DateLastUpdated = ''2015-01-08T16:22:31'' where Id=3047
update Clerk set DateLastUpdated = ''2015-01-08T16:23:04'' where Id=3048
update Clerk set DateLastUpdated = ''2015-01-08T16:23:26'' where Id=3056
update Clerk set DateLastUpdated = ''2015-01-08T16:23:52'' where Id=31219190
update Clerk set DateLastUpdated = ''2015-01-08T16:24:12'' where Id=15859845
update Clerk set DateLastUpdated = ''2015-01-08T16:24:32'' where Id=15859844
update Clerk set DateLastUpdated = ''2015-01-08T16:25:13'' where Id=3060
update Clerk set DateLastUpdated = ''2015-01-08T16:25:36'' where Id=3063
update Clerk set DateLastUpdated = ''2015-01-08T16:25:59'' where Id=3067
update Clerk set DateLastUpdated = ''2015-01-08T16:26:29'' where Id=3070
update Clerk set DateLastUpdated = ''2015-01-08T16:27:31'' where Id=3071
update Clerk set DateLastUpdated = ''2015-01-08T16:27:52'' where Id=3075
update Clerk set DateLastUpdated = ''2015-01-08T16:28:07'' where Id=3076
update Clerk set DateLastUpdated = ''2015-01-08T16:28:33'' where Id=3083
update Clerk set DateLastUpdated = ''2015-01-08T16:29:21'' where Id=3086
update Clerk set DateLastUpdated = ''2015-01-08T16:29:39'' where Id=3085
update Clerk set DateLastUpdated = ''2015-01-08T16:30:10'' where Id=3087
update Clerk set DateLastUpdated = ''2015-01-08T16:30:26'' where Id=3088
update Clerk set DateLastUpdated = ''2015-01-08T16:30:57'' where Id=3090
update Clerk set DateLastUpdated = ''2015-01-08T16:31:14'' where Id=3091
update Clerk set DateLastUpdated = ''2015-01-08T16:31:40'' where Id=3094
update Clerk set DateLastUpdated = ''2015-01-08T16:32:03'' where Id=3095
update Clerk set DateLastUpdated = ''2015-01-08T16:32:24'' where Id=3097
update Clerk set DateLastUpdated = ''2015-01-08T16:32:53'' where Id=3099
update Clerk set DateLastUpdated = ''2015-01-08T16:33:10'' where Id=3098
update Clerk set DateLastUpdated = ''2015-01-08T16:33:54'' where Id=3105
update Clerk set DateLastUpdated = ''2015-01-08T16:34:12'' where Id=3104
update Clerk set DateLastUpdated = ''2015-01-08T16:35:14'' where Id=3109
update Clerk set DateLastUpdated = ''2015-01-08T16:35:43'' where Id=3108
update Clerk set DateLastUpdated = ''2015-01-08T16:36:12'' where Id=3111
update Clerk set DateLastUpdated = ''2015-01-08T16:36:17'' where Id=3111
update Clerk set DateLastUpdated = ''2015-01-08T16:36:37'' where Id=51264214
update Clerk set DateLastUpdated = ''2015-01-08T16:37:05'' where Id=3112
update Clerk set DateLastUpdated = ''2015-01-08T16:37:18'' where Id=3114
update Clerk set DateLastUpdated = ''2015-01-08T16:37:42'' where Id=3113
update Clerk set DateLastUpdated = ''2015-01-08T16:37:57'' where Id=3115
update Clerk set DateLastUpdated = ''2015-01-08T16:38:13'' where Id=31219188
update Clerk set DateLastUpdated = ''2015-01-08T16:38:16'' where Id=31219188
update Clerk set DateLastUpdated = ''2015-01-08T16:38:30'' where Id=3118
')

end