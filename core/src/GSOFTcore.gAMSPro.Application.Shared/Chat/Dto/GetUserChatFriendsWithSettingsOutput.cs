using Castle.Components.DictionaryAdapter;
using GSOFTcore.gAMSPro.Friendships.Dto;
using System;
using System.Collections.Generic;

namespace GSOFTcore.gAMSPro.Chat.Dto
{
    public class GetUserChatFriendsWithSettingsOutput
    {
        public DateTime ServerTime { get; set; }

        public List<FriendDto> Friends { get; set; }

        public GetUserChatFriendsWithSettingsOutput()
        {
            Friends = new EditableList<FriendDto>();
        }
    }
}