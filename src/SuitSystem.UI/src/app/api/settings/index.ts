
import { createUserSetting } from "./createUserSetting";
import { deleteUserSetting } from "./deleteUserSetting";
import { getUserSetting } from "./getUserSetting";
import { getUserSettingsList } from "./getUserSettingsList";
import { updateUserSetting } from "./updateUserSetting";

export default {
    List: getUserSettingsList,
    Get: getUserSetting,
    Delete: deleteUserSetting,
    Create: createUserSetting,
    Update: updateUserSetting,
}