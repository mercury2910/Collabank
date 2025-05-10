using System.Collections.Generic;

namespace GSOFTcore.gAMSPro.Chat.Dto
{
    public class ChatUserWithMessagesDto : ChatUserDto
    {
        public List<ChatMessageDto> Messages { get; set; }
    }
}